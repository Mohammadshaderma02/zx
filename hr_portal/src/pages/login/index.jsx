// pages/LoginScreen.js
import React, { useState, useEffect } from 'react';
import {
  Box,
  Typography,
  Container,
  CircularProgress
} from '@mui/material';
import { useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { authService } from '../../services/api';
import LogoImg from "../../assets/images/Logo.svg";

// Import reusable components
import CustomInput from '../../components/CustomInput';
import PasswordInput from '../../components/PasswordInput';
import CustomButton from '../../components/CustomButton';
import FormContainer from '../../components/FormContainer';
import LoginBackground from '../../assets/images/LoginScreen.png';

const ZainLoginScreen = () => {
  const [formData, setFormData] = useState({
    username: '',
    password: '',
  });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const [authChecking, setAuthChecking] = useState(true);
  const [windowsAuthFailed, setWindowsAuthFailed] = useState(false);
  
  const navigate = useNavigate();
  const location = useLocation();
  const { login, isAuthenticated } = useAuth();
  
  // Get the intended destination or default to dashboard
  const from = location.state?.from?.pathname || '/dashboard';

  // Redirect if already authenticated
  useEffect(() => {
    if (isAuthenticated) {
      navigate(from, { replace: true });
    }
  }, [isAuthenticated, navigate, from]);

  // Check for Windows Authentication on component mount
  useEffect(() => {
    if (!isAuthenticated) {
      checkWindowsAuth();
    }
  }, [isAuthenticated]);

  const checkWindowsAuth = async () => {
    try {
      setAuthChecking(true);
      
      // Try Windows Authentication first
      const response = await authService.checkWindowsAuth();

      if (response.status === 200 && response.data) {
        console.log('Windows Auth response:', response.data);
        
        // Handle the service response structure
        const serviceResponse = response.data;
        
        // Check if the service response indicates success
        // Note: your sample shows isSuccess: false, but data.success: true
        // We'll check both to be safe
        const isAuthSuccessful = (
          (serviceResponse.isSuccess !== false && serviceResponse.data?.success) ||
          (serviceResponse.data?.success && serviceResponse.data?.token && serviceResponse.data?.user)
        );

        if (isAuthSuccessful) {
          console.log('Windows Auth successful:', serviceResponse);
          
          // Handle successful Windows authentication
          const loginResult = await login(serviceResponse);
          if (loginResult.success) {
            navigate(from, { replace: true });
          } else {
            console.error('Login failed after Windows auth:', loginResult.error);
            setWindowsAuthFailed(true);
          }
          return;
        }
      }
      
      // If Windows auth fails, show traditional login
      console.log('Windows Auth not successful, showing login form');
      setWindowsAuthFailed(true);
      
    } catch (error) {
      console.log('Windows Auth not available:', error.message);
      setWindowsAuthFailed(true);
    } finally {
      setAuthChecking(false);
    }
  };

  const handleInputChange = (field) => (event) => {
    setFormData(prev => ({
      ...prev,
      [field]: event.target.value
    }));
    
    // Clear error when user starts typing
    if (errors[field]) {
      setErrors(prev => ({
        ...prev,
        [field]: ''
      }));
    }
  };

  const validateForm = () => {
    const newErrors = {};
    
    if (!formData.username.trim()) {
      newErrors.username = 'Username is required';
    }
    
    if (!formData.password.trim()) {
      newErrors.password = 'Password is required';
    } else if (formData.password.length < 6) {
      newErrors.password = 'Password must be at least 6 characters';
    }
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleTraditionalLogin = async (e) => {
    e.preventDefault();
    
    if (!validateForm()) {
      return;
    }

    setLoading(true);
    
    try {
      const response = await authService.login({
        employeeNT: formData.username,
        username: formData.username,
        password: formData.password
      });

      console.log('Login response:', response);

      // Handle ServiceResponse structure
      if (response.status === 200 && response.data) {
        const serviceResponse = response.data;
              console.log('Login responsssse:', serviceResponse);

        // Check multiple success indicators based on your API structure
        const isLoginSuccessful = (
          // Case 1: isSuccess is not false AND we have data with success and token
          (
           serviceResponse.data?.success && 
           serviceResponse.data?.token && 
           serviceResponse.data?.user) ||
          
          // Case 2: Direct success in data (in case structure changes)
          (serviceResponse.success && 
           serviceResponse.token && 
           serviceResponse.user)
        );

        if (isLoginSuccessful) {
          console.log('Traditional login successful:', serviceResponse);
          
          const loginResult = await login(serviceResponse);
          if (loginResult.success) {
            navigate(from, { replace: true });
          } else {
            setErrors({ general: 'Failed to process login. Please try again.' });
          }
        } else {
          // Handle service-level errors
          const errorMessage = serviceResponse.errorMessage || 
                             serviceResponse.errorMessageAr || 
                             'Login failed. Please check your credentials.';
          setErrors({ general: errorMessage });
        }
      }
      
    } catch (error) {
      console.error('Login error:', error);
      
      if (error.response) {
        // Server responded with error status
        const serviceResponse = error.response.data;
        
        if (serviceResponse && (serviceResponse.errorMessage || serviceResponse.errorMessageAr)) {
          const errorMessage = serviceResponse.errorMessage || serviceResponse.errorMessageAr;
          setErrors({ general: errorMessage });
        } else if (error.response.status === 401) {
          const errorMessage = error.response.data?.message || 'Invalid username or password.';
          setErrors({ general: errorMessage });
        } else if (error.response.status === 417) {
          const errorMessage = serviceResponse?.errorMessage || 
                             serviceResponse?.errorMessageAr || 
                             'An error occurred during login.';
          setErrors({ general: errorMessage });
        } else {
          setErrors({ general: 'Login failed. Please check your credentials.' });
        }
      } else if (error.request) {
        setErrors({ general: 'Network error. Please check your connection and try again.' });
      } else {
        setErrors({ general: 'Login failed. Please try again.' });
      }
    } finally {
      setLoading(false);
    }
  };

  const retryWindowsAuth = () => {
    setWindowsAuthFailed(false);
    setErrors({});
    checkWindowsAuth();
  };

  // Show loading spinner while checking Windows auth
  if (authChecking) {
    return (
      <Box
        sx={{
          minHeight: '100vh',
          backgroundImage: `url(${LoginBackground})`,
          backgroundSize: 'cover',
          backgroundRepeat: 'no-repeat',
          backgroundPosition: 'center',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          padding: 2,
        }}
      >
        <Container maxWidth="sm">
          <Box
            sx={{
              textAlign: 'center',
              color: 'white',
            }}
          >
            <img src={LogoImg} alt="Zain Logo" style={{ marginBottom: '2rem' }} />
            <CircularProgress sx={{ color: 'white', marginBottom: '1rem' }} />
            <Typography variant="h6">
              Checking Windows Authentication...
            </Typography>
          </Box>
        </Container>
      </Box>
    );
  }

  // Show traditional login form if Windows auth failed
  return (
    <Box
      sx={{
        minHeight: '100vh',
        backgroundImage: `url(${LoginBackground})`,
        backgroundSize: 'cover',
        backgroundRepeat: 'no-repeat',
        backgroundPosition: 'center',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: 2,
      }}
    >
      <Container maxWidth="sm">
        {/* Logo and Title */}
        <Box
          sx={{
            textAlign: 'center',
            marginBottom: 4,
          }}
        >
          <Box
            sx={{
              display: 'inline-flex',
              alignItems: 'center',
              marginBottom: 1,
            }}
          >
            <img src={LogoImg} alt="Zain Logo" />
          </Box>
          <Typography
            variant="h6"
            sx={{
              color: 'white',
              fontWeight: 300,
              fontSize: '1.5rem',
              letterSpacing: '1px',
            }}
          >
            Human Resources Department
          </Typography>
        </Box>

        {/* Login Form using reusable components */}
        <FormContainer title="Login" onSubmit={handleTraditionalLogin}>
          {/* Windows Auth Fallback Message */}
          {windowsAuthFailed && (
            <Box
              sx={{
                backgroundColor: '#fff3cd',
                color: '#856404',
                padding: 2,
                borderRadius: 1,
                marginBottom: 2,
                textAlign: 'center'
              }}
            >
              Windows Authentication not available. Please login with your credentials.
              <Box sx={{ marginTop: 1 }}>
                <CustomButton
                  onClick={retryWindowsAuth}
                  variant="outlined"
                  size="small"
                  sx={{ 
                    color: '#856404', 
                    borderColor: '#856404',
                    '&:hover': {
                      backgroundColor: '#856404',
                      color: 'white'
                    }
                  }}
                >
                  Retry Windows Auth
                </CustomButton>
              </Box>
            </Box>
          )}

          {/* General Error Message */}
          {errors.general && (
            <Box
              sx={{
                backgroundColor: '#ffebee',
                color: '#c62828',
                padding: 2,
                borderRadius: 1,
                marginBottom: 2,
                textAlign: 'center'
              }}
            >
              {errors.general}
            </Box>
          )}

          {/* Username Input */}
          <CustomInput
            label="Username (NT)"
            value={formData.username}
            onChange={handleInputChange('username')}
            placeholder="Enter your username"
            disabled={loading}
            error={!!errors.username}
            helperText={errors.username}
          />

          {/* Password Input */}
          <PasswordInput
            label="Password"
            value={formData.password}
            onChange={handleInputChange('password')}
            placeholder="Enter your password"
            disabled={loading}
            error={!!errors.password}
            helperText={errors.password}
          />

          {/* Login Button */}
          <CustomButton
            type="submit"
            loading={loading}
            disabled={loading}
          >
            Login
          </CustomButton>
        </FormContainer>

        {/* Copyright */}
        <Typography
          variant="body2"
          sx={{
            textAlign: 'center',
            color: 'white',
            marginTop: 3,
            opacity: 0.8,
          }}
        >
          © 2025 Copyright Zain. All rights reserved
        </Typography>
      </Container>
    </Box>
  );
};

export default ZainLoginScreen;