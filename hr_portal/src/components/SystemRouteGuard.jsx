// components/SystemRouteGuard.js
import React from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import { Box, Container, Alert, Button, Typography } from '@mui/material';
import { Lock as LockIcon, ArrowBack as BackIcon } from '@mui/icons-material';
import Header from './Header';

const SystemRouteGuard = ({ children, requiredSystemId, requiredPermissions = [] }) => {
  const { user, hasSystemAccess, hasPermission, getSystemInfo } = useAuth();
  const location = useLocation();

  // If user is not authenticated, redirect to login
  if (!user) {
    return <Navigate to="/" state={{ from: location }} replace />;
  }

  // If no system ID is required, allow access
  if (!requiredSystemId) {
    return children;
  }

  // Check if user has access to the system
  const systemInfo = getSystemInfo(requiredSystemId);
  const hasAccess = hasSystemAccess(requiredSystemId);

  // Check specific permissions if required
  const hasRequiredPermissions = requiredPermissions.length === 0 || 
    requiredPermissions.every(permissionId => hasPermission(requiredSystemId, permissionId));

  if (!hasAccess || !hasRequiredPermissions) {
    return (
      <Box sx={{ flexGrow: 1, minHeight: '100vh' }}>
        <Header title="Access Denied" />
        <Container maxWidth="md" sx={{ py: 6 }}>
          <Alert 
            severity="error" 
            sx={{ 
              borderRadius: 2, 
              p: 4,
              display: 'flex',
              flexDirection: 'column',
              alignItems: 'center',
              textAlign: 'center'
            }}
            icon={<LockIcon sx={{ fontSize: 48 }} />}
          >
            <Typography variant="h5" gutterBottom sx={{ fontWeight: 600 }}>
              Access Denied
            </Typography>
            
            {!hasAccess ? (
              <Typography variant="body1" sx={{ mb: 3 }}>
                You don't have access to {systemInfo?.systemName || 'this system'}. 
                Please contact your administrator to request access.
              </Typography>
            ) : (
              <Typography variant="body1" sx={{ mb: 3 }}>
                You don't have the required permissions to access this section of {systemInfo?.systemName}.
                Please contact your administrator for additional permissions.
              </Typography>
            )}

            <Box sx={{ display: 'flex', gap: 2, mt: 2 }}>
              <Button
                variant="contained"
                color="primary"
                startIcon={<BackIcon />}
                onClick={() => window.history.back()}
              >
                Go Back
              </Button>
              
              <Button
                variant="outlined"
                color="primary"
                onClick={() => window.location.href = '/dashboard'}
              >
                Go to Dashboard
              </Button>
            </Box>

            {/* System Information */}
            {systemInfo && (
              <Box sx={{ mt: 4, p: 2, backgroundColor: '#f8f9fa', borderRadius: 1, width: '100%' }}>
                <Typography variant="subtitle2" gutterBottom>
                  System Information:
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  <strong>System:</strong> {systemInfo.systemName} ({systemInfo.systemCode})
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  <strong>Access Level:</strong> {systemInfo.accessLevel}
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  <strong>Your Current Permissions:</strong> {systemInfo.totalPermissions} total
                </Typography>
              </Box>
            )}
          </Alert>
        </Container>
      </Box>
    );
  }

  // User has access, render the protected component
  return children;
};

export default SystemRouteGuard;