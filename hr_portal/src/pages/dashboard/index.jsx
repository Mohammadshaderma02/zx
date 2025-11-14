// pages/Dashboard.js - Exact Design Match
import React, { useState } from 'react';
import {
  Box,
  Container,
  Grid,
  Card,
  CardContent,
  Typography,
  AppBar,
  Toolbar,
  Button,
  Snackbar,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  CircularProgress,
  Alert,
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';

// Import icons
import {
  AccountBalance as MosqueIcon,
  ChildCare as NurseryIcon,
  Groups as CoachingIcon,
  Psychology as SkillGapIcon,
  School as LearningIcon,
  Laptop as HandsetIcon,
  CloudQueue as DocumentumIcon,
  Business as ZainiacIcon,
  AccountTree as ZainFlowIcon,
  Assessment as BPMIcon,
} from '@mui/icons-material';
import Header from '../../components/Header';
import CoachingImg from "../../assets/images/Coaching.png";

const ZainDashboard = () => {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const [loading, setLoading] = useState(false);
  const [snackbar, setSnackbar] = useState({ open: false, message: '', severity: 'info' });
  const [confirmDialog, setConfirmDialog] = useState({ open: false, system: null });

  // Icon mapping for each system
  const getSystemIcon = (systemCode, systemName) => {
    const iconProps = { sx: { fontSize: 60, color: 'white', mb: 2 } };
    
    const iconMap = {
      'ZainUmrah': <MosqueIcon {...iconProps} />,
      'skillGap': <SkillGapIcon {...iconProps} />,
      'skill Gap': <SkillGapIcon {...iconProps} />,
      'nursery': <NurseryIcon {...iconProps} />,
      'coaching': <CoachingIcon {...iconProps} />,
      'learning': <LearningIcon {...iconProps} />,
      'handset': <HandsetIcon {...iconProps} />,
      'documentum': <DocumentumIcon {...iconProps} />,
      'zainiac': <ZainiacIcon {...iconProps} />,
      'zainflow': <ZainFlowIcon {...iconProps} />,
      'bpm': <BPMIcon {...iconProps} />,
    };

    const key = Object.keys(iconMap).find(k => 
      systemCode?.toLowerCase().includes(k.toLowerCase()) ||
      systemName?.toLowerCase().includes(k.toLowerCase())
    );

    return key ? iconMap[key] : <BPMIcon {...iconProps} />;
  };

  // System colors matching the design
  const getSystemColor = (system, index) => {
    const colors = [
      '#2D5F5F', // Teal - Zain Umrah
      '#8E44AD', // Purple - Nursery Requests  
      '#2980B9', // Blue - Coaching Program
      '#2D5F5F', // Teal - Skill Gap
      '#8E44AD', // Purple - Zain Learning
      '#8E44AD', // Purple - Employee Handset
      '#2980B9', // Blue - Documentum
      '#2D5F5F', // Teal - Zainiac
      '#8E44AD', // Purple - ZainFlow
      '#2D5F5F', // Teal - BPM
    ];
    
    return colors[index % colors.length];
  };

  // Get internal route based on system code
  const getInternalRoute = (systemCode, systemName) => {
    const routeMap = {
      'ZainUmrah': '/zain-umrah',
      'skillGap': '/skill-gap',
      'skill Gap': '/skill-gap',
      'CoachingProgram':'/CoachingProgram',
      'nursery': '/nursery-requests',
      'coaching': '/coaching-program',
      'learning': '/zain-learning',
      'handset': '/handset-requests',
      'documentum': '/documentum',
      'zainiac': '/zainiac',
      'zainflow': '/zainflow',
      'bpm': '/bpm',
    };

    const key = Object.keys(routeMap).find(k => 
      systemCode?.toLowerCase().includes(k.toLowerCase()) ||
      systemName?.toLowerCase().includes(k.toLowerCase())
    );

    return key ? routeMap[key] : `/system/${systemCode?.toLowerCase()}`;
  };

  const hasSystemAccess = (systemId) => {
    if (!user || !user.availableSystems) {
      return false;
    }
    return user.availableSystems.some(system => system.systemId === systemId);
  };

  const handleSystemClick = (system) => {
    console.log('System clicked:', system);
    
    if (!hasSystemAccess(system.systemId)) {
      setSnackbar({
        open: true,
        message: 'You do not have access to this system.',
        severity: 'error'
      });
      return;
    }

    // if (system.requiresManager) {
    //   setConfirmDialog({
    //     open: true,
    //     system: system
    //   });
    //   return;
    // }

    navigateToSystem(system);
  };

  const navigateToSystem = (system) => {
    setLoading(true);

    try {
      if (system.isInternal) {
        const internalRoute = getInternalRoute(system.systemCode, system.systemName);
        console.log(`Navigating to internal system: ${system.systemName} -> ${internalRoute}`);
        
        navigate(internalRoute, {
          state: {
            systemInfo: system,
            headerTitle: system.systemName,
            systemId: system.systemId,
            permissions: user?.systemPermissions?.[system.systemId]?.permissions || []
          }
        });
      } else {
        if (system.baseUrl) {
          console.log(`Opening external system: ${system.systemName} -> ${system.baseUrl}`);
          
          let url = system.baseUrl;
          const separator = url.includes('?') ? '&' : '?';
          url += `${separator}employeeNT=${encodeURIComponent(user?.employeeNT || '')}`;
          url += `&systemId=${system.systemId}`;
          
          window.open(url, '_blank', 'noopener,noreferrer');
        } else {
          setSnackbar({
            open: true,
            message: 'External system URL not configured.',
            severity: 'warning'
          });
        }
      }
    } catch (error) {
      console.error('Navigation error:', error);
      setSnackbar({
        open: true,
        message: 'Failed to access system. Please try again.',
        severity: 'error'
      });
    } finally {
      setLoading(false);
    }
  };

  const handleConfirmAccess = () => {
    if (confirmDialog.system) {
      navigateToSystem(confirmDialog.system);
    }
    setConfirmDialog({ open: false, system: null });
  };

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  const handleCloseSnackbar = () => {
    setSnackbar({ ...snackbar, open: false });
  };

  const availableSystems = user?.availableSystems || [];

  if (!user) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh' }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box sx={{ flexGrow: 1, backgroundColor: '#f8f9fa', minHeight: '100vh' }}>
      {/* Header - Exact match to design */}
  <Header/>

      {/* Main Content */}
      <Container maxWidth="xl" sx={{ py: 4 }}>
        {/* Hero Section - Exact match */}
  <Box
  onClick={()=>  window.open('https://internalservices.jo.zain.com/Coaching', '_blank')

  }
          sx={{
            backgroundImage: `url(${CoachingImg})`,
            backgroundSize: 'cover',
            backgroundRepeat: 'no-repeat',
             padding: 4,
            marginBottom: 4,
            color: 'white',
            height: '400px',
            position: 'relative',
            overflow: 'hidden',
            display: 'flex',
            alignItems: 'center',
          }}
        >
          <Box sx={{ zIndex: 1 }}>
         
         
          </Box>
          
          {/* Decorative Elements */}
          <Box
            sx={{
              position: 'absolute',
              top: 20,
              right: 100,
              width: 60,
              height: 60,
              background: 'rgba(255, 255, 255, 0.1)',
               transform: 'rotate(45deg)',
            }}
          />
          <Box
            sx={{
              position: 'absolute',
              bottom: 30,
              right: 50,
              width: 80,
              height: 80,
              background: 'rgba(255, 255, 255, 0.05)',
             }}
          />
        </Box>

        {/* Systems Grid - Exact match */}
        <Grid container  spacing={2} sx={{ mb: 4 }}>
          {availableSystems.map((system, index) => (
            <Grid item xs={12} sm={6} md={4} lg={2} key={system.systemId}>
              <Card
                sx={{
                  height: 200,
                  width:283,
                  backgroundColor: getSystemColor(system, index),
                  cursor: 'pointer',
                  transition: 'all 0.3s ease',
                  borderRadius: '12px',
                  border: 'none',
                  boxShadow: '0 4px 20px rgba(0,0,0,0.1)',
                  '&:hover': {
                    transform: 'translateY(-8px)',
                    boxShadow: '0 8px 30px rgba(0,0,0,0.2)',
                  },
                }}
                onClick={() => handleSystemClick(system)}
              >
                <CardContent
                  sx={{
                    display: 'flex',
                    flexDirection: 'column',
                    alignItems: 'center',
                    justifyContent: 'center',
                    height: '100%',
                    textAlign: 'center',
                    padding: 3,
                    '&:last-child': {
                      paddingBottom: 3,
                    },
                  }}
                >
                  {/* System Icon */}
                  {system.iconBase64 ? (
                    <img
                      src={system.iconBase64}
                      alt={system.systemName}
                      style={{ 
                       
                        marginBottom: 16,
                        filter: 'brightness(0) invert(1)'
                      }}
                    />
                  ) : (
                    getSystemIcon(system.systemCode, system.systemName)
                  )}

                  {/* System Name */}
                  <Typography
                    variant="h6"
                    sx={{
                      color: 'white',
                      fontWeight: 600,
                      fontSize: '18px',
                      lineHeight: 1.2,
                      textAlign: 'center',
                      letterSpacing: '0.5px'
                    }}
                  >
                    {system.systemName}
                  </Typography>
                </CardContent>
              </Card>
            </Grid>
          ))}
        </Grid>

        {/* Footer - Exact match */}
        <Box sx={{ textAlign: 'center', py: 3 }}>
          <Typography 
            variant="body2" 
            sx={{ 
              color: '#999',
              fontSize: '14px',
              fontWeight: 400
            }}
          >
            © 2025 Copyright Zain. All rights reserved
          </Typography>
        </Box>
      </Container>

      {/* Loading Overlay */}
      {loading && (
        <Box
          sx={{
            position: 'fixed',
            top: 0,
            left: 0,
            right: 0,
            bottom: 0,
            backgroundColor: 'rgba(0,0,0,0.5)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            zIndex: 9999,
          }}
        >
          <CircularProgress sx={{ color: 'white' }} />
        </Box>
      )}

 

      {/* Snackbar */}
      <Snackbar
        open={snackbar.open}
        autoHideDuration={6000}
        onClose={handleCloseSnackbar}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert
          onClose={handleCloseSnackbar}
          severity={snackbar.severity}
          sx={{ width: '100%' }}
        >
          {snackbar.message}
        </Alert>
      </Snackbar>
    </Box>
  );
};

export default ZainDashboard;