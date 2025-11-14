// services/api.js
import axios from 'axios';
const isLive=true;
// Create axios instance with base configuration
const api = axios.create({
  baseURL: isLive?'https://internalservices.jo.zain.com/ZainHR_API/api':'https://localhost:7086/api',
  withCredentials: true, // Important for Windows authentication
  headers: {
    'Content-Type': 'application/json',
    'Accept': 'application/json',
  },
});

// Request interceptor to add auth token
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('authToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    
    // Log request for debugging
    console.log(`🚀 ${config.method?.toUpperCase()} ${config.url}`, {
      headers: config.headers,
      data: config.data
    });
    
    return config;
  },
  (error) => {
    console.error('Request error:', error);
    return Promise.reject(error);
  }
);

// Response interceptor to handle common responses and errors
api.interceptors.response.use(
  (response) => {
    // Log successful response
    console.log(`✅ ${response.config.method?.toUpperCase()} ${response.config.url}`, {
      status: response.status,
      data: response.data
    });
    
    return response;
  },
  (error) => {
    console.error(`❌ ${error.config?.method?.toUpperCase()} ${error.config?.url}`, {
      status: error.response?.status,
      data: error.response?.data,
      message: error.message
    });
    
    // Handle token expiration
    if (error.response?.status === 401) {
      const currentPath = window.location.pathname;
      
      // Only redirect if not already on login page
      if (currentPath !== '/EmployeePortal' && currentPath !== '/') {
        // Clear stored auth data
        localStorage.removeItem('authToken');
        localStorage.removeItem('tokenExpiry');
        localStorage.removeItem('userInfo');
        
        // Redirect to login
        window.location.href = '/EmployeePortal';
      }
    }
    
    return Promise.reject(error);
  }
);

// Auth service methods
export const authService = {
  // Check Windows authentication
  checkWindowsAuth: () => api.get('/Auth/windows-auth'),
  
  // Traditional login
  login: (credentials) => api.post('/Auth/login', credentials),
  
  // Logout
  logout: () => {
    localStorage.removeItem('authToken');
    localStorage.removeItem('tokenExpiry');
    localStorage.removeItem('userInfo');
    window.location.href = '/EmployeePortal';
  },
  
  // Check if user is authenticated
  isAuthenticated: () => {
    const token = localStorage.getItem('authToken');
    const expiry = localStorage.getItem('tokenExpiry');
    
    if (!token || !expiry) return false;
    
    // Check if token is expired
    const expiryDate = new Date(expiry);
    const now = new Date();
    
    if (expiryDate <= now) {
      // Token expired, clear storage
      authService.logout();
      return false;
    }
    
    return true;
  },
  
  // Get current user info
  getCurrentUser: () => {
    const userInfo = localStorage.getItem('userInfo');
    return userInfo ? JSON.parse(userInfo) : null;
  },
  
  // Get auth token
  getToken: () => localStorage.getItem('authToken'),
};

// Employee service methods
export const employeeService = {
  // Get employee profile
  getProfile: () => api.get('/Employee/profile'),
  
  // Update employee profile
  updateProfile: (data) => api.put('/Employee/profile', data),
  
  // Get employee list (for HR)
  getEmployees: (params) => api.get('/Employee', { params }),
};

// Permission service methods
export const permissionService = {
  // Get user permissions
  getUserPermissions: () => api.get('/Permission/user-permissions'),
  
  // Check specific permission
  hasPermission: (permission) => api.get(`/Permission/check/${permission}`),
};

export default api;