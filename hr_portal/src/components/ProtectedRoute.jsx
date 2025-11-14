// components/ProtectedRoute.js
import React from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { Box, CircularProgress, Typography } from '@mui/material';

const ProtectedRoute = ({ children, requiredPermissions = [], requireAll = false }) => {
  const { isAuthenticated, loading, user, hasPermission, hasAnyPermission, hasAllPermissions } = useAuth();
  const location = useLocation();

  // Show loading spinner while checking authentication
  if (loading) {
    return (
      <Box
        sx={{
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          justifyContent: 'center',
          minHeight: '100vh',
          gap: 2,
        }}
      >
        <CircularProgress />
        <Typography variant="h6">Loading...</Typography>
      </Box>
    );
  }

  // Redirect to login if not authenticated
  if (!isAuthenticated) {
    return <Navigate to="/EmployeePortal" state={{ from: location }} replace />;
  }

  // Check permissions if required
  if (requiredPermissions.length > 0) {
    let hasAccess = false;
    
    if (requireAll) {
      // User must have ALL specified permissions
      hasAccess = hasAllPermissions(requiredPermissions);
    } else {
      // User must have at least ONE of the specified permissions
      hasAccess = hasAnyPermission(requiredPermissions);
    }

    if (!hasAccess) {
      return (
        <Box
          sx={{
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            justifyContent: 'center',
            minHeight: '100vh',
            gap: 2,
            padding: 3,
          }}
        >
          <Typography variant="h4" color="error" gutterBottom>
            Access Denied
          </Typography>
          <Typography variant="body1" align="center" sx={{ maxWidth: 500 }}>
            You don't have the required permissions to access this page.
          </Typography>
          <Typography variant="body2" color="text.secondary" align="center">
            Required permissions: {requiredPermissions.join(', ')}
          </Typography>
          <Typography variant="body2" color="text.secondary" align="center">
            Your permissions: {user?.permissions?.join(', ') || 'None'}
          </Typography>
        </Box>
      );
    }
  }

  return children;
};

export default ProtectedRoute;