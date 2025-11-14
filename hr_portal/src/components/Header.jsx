// components/Header.js
import React from 'react';
import {
  AppBar,
  Toolbar,
  Box,
  Typography,
  Button,
} from '@mui/material';
import { useAuth } from '../contexts/AuthContext';
import { useNavigate } from 'react-router-dom';
import LogoImg from "../assets/images/Logo.svg";

const Header = ({ 
  title = "HR", 
  showBackButton = false, 
  backgroundColor = 'linear-gradient(90deg, #06424D 0%, #189C8D 100%)',
  onBackClick = null 
}) => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
  };

  const handleBackClick = () => {
    if (onBackClick) {
      onBackClick();
    } else {
      navigate('/dashboard');
    }
  };

  return (
    <AppBar 
      position="static" 
      elevation={0}
      sx={{ 
        background: backgroundColor,
        borderBottom: '1px solid #51AFAD'
      }}
    >
      <Toolbar sx={{ justifyContent: 'space-between' }}>
        {/* Left Side - Logo and Title */}
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          {/* Back Button (if needed) */}
          {showBackButton && (
            <Button
              onClick={handleBackClick}
              sx={{
                color: 'white',
                minWidth: 'auto',
                padding: 1,
                '&:hover': {
                  backgroundColor: 'rgba(255, 255, 255, 0.1)',
                },
              }}
            >
              ←
            </Button>
          )}
          
          {/* Logo */}
          <img 
            src={LogoImg} 
            alt="Zain Logo" 
            style={{ height: '40px' }} 
          />
          
          {/* Title */}
            <Typography 
            variant="h5" 
            component="div" 
            sx={{ 
              color: 'white',
              letterSpacing: '1px'
            }}
          >
            |  
          </Typography>
          <Typography 
            variant="h4" 
            component="div" 
            sx={{ 
              color: 'white',
              letterSpacing: '1px'
            }}
          >
           {title}
          </Typography>
        </Box>

        {/* Right Side - User Info and Logout */}
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          <Typography 
            variant="body1" 
            sx={{ 
              color: 'white',
              fontWeight: 500
            }}
          >
            {user?.name || 'Mohammad Ahmed Khalid'}
          </Typography>
          <Button
            variant="contained"
            onClick={handleLogout}
            sx={{
              backgroundColor: '#10706E',
              border: '1px solid #51AFAD',
              borderRadius: '6px',
              textTransform: 'none',
              fontWeight: 500,
              px: 3,
              '&:hover': {
                backgroundColor: '#0d5a58',
                borderColor: '#51AFAD',
              }
            }}
          >
            Logout
          </Button>
        </Box>
      </Toolbar>
    </AppBar>
  );
};

export default Header;