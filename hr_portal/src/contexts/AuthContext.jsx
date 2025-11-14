// contexts/AuthContext.js
import React, { createContext, useContext, useState, useEffect } from 'react';
import { authService } from '../services/api';

const AuthContext = createContext({});

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [userPermissions, setUserPermissions] = useState(null);
  const [token, setToken] = useState(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [loading, setLoading] = useState(true);

  // Initialize auth state from localStorage
  useEffect(() => {
    initializeAuth();
  }, []);

  const initializeAuth = () => {
    try {
      const savedToken = localStorage.getItem('authToken');
      const savedUser = localStorage.getItem('userData');
      const savedPermissions = localStorage.getItem('userPermissions');
      const tokenExpiry = localStorage.getItem('tokenExpiry');

      if (savedToken && savedUser && tokenExpiry) {
        const now = new Date().getTime();
        const expiryTime = new Date(tokenExpiry).getTime();

        if (now < expiryTime) {
          setToken(savedToken);
          setUser(JSON.parse(savedUser));
          setUserPermissions(savedPermissions ? JSON.parse(savedPermissions) : null);
          setIsAuthenticated(true);
        } else {
          // Token expired, clear storage
          clearAuthData();
        }
      }
    } catch (error) {
      console.error('Error initializing auth:', error);
      clearAuthData();
    } finally {
      setLoading(false);
    }
  };

  const login = async (serviceResponse) => {
    try {
      console.log(serviceResponse);
      
      // Handle the service response structure from your API
      if (serviceResponse && serviceResponse.data) {
        const { success, token, expiresAt, user: userData } = serviceResponse.data;
        
        if (success && token && userData) {
          // Store auth data
          localStorage.setItem('authToken', token);
          localStorage.setItem('userData', JSON.stringify(userData));
          localStorage.setItem('tokenExpiry', expiresAt);
          
          // Store permissions separately for easier access
          if (userData.systemPermissions) {
            localStorage.setItem('userPermissions', JSON.stringify(userData.systemPermissions));
            setUserPermissions(userData.systemPermissions);
          }

          // Update state
          setToken(token);
          setUser(userData);
          setIsAuthenticated(true);

          return { success: true, user: userData };
        }
      }
      
      return { success: false, error: 'Invalid response format' };
    } catch (error) {
      console.error('Login error:', error);
      return { success: false, error: error.message };
    }
  };

  const logout = () => {
    clearAuthData();
    // Optionally call logout API
    // authService.logout();
  };

  const clearAuthData = () => {
    localStorage.removeItem('authToken');
    localStorage.removeItem('userData');
    localStorage.removeItem('userPermissions');
    localStorage.removeItem('tokenExpiry');
    
    setToken(null);
    setUser(null);
    setUserPermissions(null);
    setIsAuthenticated(false);
  };

  // Helper function to check if user has specific permission
  const hasPermission = (systemId, securityId) => {
    if (!userPermissions || !userPermissions[systemId]) {
      return false;
    }
    
    return userPermissions[systemId].permissions.some(
      permission => permission.securityId === securityId
    );
  };

  // Helper function to check if user has access to a system
  const hasSystemAccess = (systemId) => {
    if (!user || !user.availableSystems) {
      return false;
    }
    return user.availableSystems.some(system => system.systemId === systemId);
  };

  // Helper function to get permissions for a specific system
  const getSystemPermissions = (systemId) => {
    if (!userPermissions || !userPermissions[systemId]) {
      return [];
    }
    return userPermissions[systemId].permissions;
  };

  // Helper function to get system info
  const getSystemInfo = (systemId) => {
    return user?.availableSystems?.find(system => system.systemId === systemId) || null;
  };

  // Helper function to check if user is in a specific group
  const isInGroup = (groupName) => {
    return user?.groups?.includes(groupName) || false;
  };

  // Helper function to get user's role level for a system
  const getSystemAccessLevel = (systemId) => {
    const systemInfo = getSystemInfo(systemId);
    return systemInfo?.accessLevel || 'No Access';
  };

  // Helper function to check if system requires manager approval
  const systemRequiresManager = (systemId) => {
    const systemInfo = getSystemInfo(systemId);
    return systemInfo?.requiresManager || false;
  };

  // Helper function to get all user permissions as a flat array
  const getAllPermissions = () => {
    return user?.permissions || [];
  };

  // Helper function to get user's full name
  const getUserDisplayName = () => {
    return user?.name || user?.employeeNT || 'Unknown User';
  };

  // Helper function to get user initials for avatar
  const getUserInitials = () => {
    const name = getUserDisplayName();
    return name.split(' ').map(n => n[0]).join('').slice(0, 2).toUpperCase();
  };

  // Helper function to check if token is about to expire (within 5 minutes)
  const isTokenExpiringSoon = () => {
    const tokenExpiry = localStorage.getItem('tokenExpiry');
    if (!tokenExpiry) return false;
    
    const now = new Date().getTime();
    const expiryTime = new Date(tokenExpiry).getTime();
    const fiveMinutes = 5 * 60 * 1000; // 5 minutes in milliseconds
    
    return (expiryTime - now) < fiveMinutes;
  };

  // Helper function to refresh token if needed
  const refreshTokenIfNeeded = async () => {
    if (isTokenExpiringSoon()) {
      try {
        // Call your refresh token API here
        // const response = await authService.refreshToken();
        // Handle the response similar to login
        console.log('Token expiring soon, should refresh');
      } catch (error) {
        console.error('Token refresh failed:', error);
        logout();
      }
    }
  };

  const value = {
    // State
    user,
    userPermissions,
    token,
    isAuthenticated,
    loading,
    
    // Actions
    login,
    logout,
    refreshTokenIfNeeded,
    
    // Helper functions
    hasPermission,
    hasSystemAccess,
    getSystemPermissions,
    getSystemInfo,
    isInGroup,
    getSystemAccessLevel,
    systemRequiresManager,
    getAllPermissions,
    getUserDisplayName,
    getUserInitials,
    isTokenExpiringSoon,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
};