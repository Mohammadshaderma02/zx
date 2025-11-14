import React from 'react';
import { Button, CircularProgress } from '@mui/material';

const CustomButton = ({
  children,
  onClick,
  type = 'button',
  variant = 'contained',
  color = 'primary',
  size = 'large',
  fullWidth = true,
  disabled = false,
  loading = false,
  startIcon = null,
  endIcon = null,
  sx = {},
  ...otherProps
}) => {
  const defaultSx = {
    backgroundColor: '#0E7074',
    color: 'white',
    padding: '12px 0',
    fontSize: '1.1rem',
    fontWeight: 600,
    borderRadius: 2,
    textTransform: 'none',
    '&:hover': {
      backgroundColor: '#0a5a5d',
    },
    '&:disabled': {
      backgroundColor: '#cccccc',
      color: '#666666',
    },
    ...sx,
  };

  return (
    <Button
      type={type}
      variant={variant}
      color={color}
      size={size}
      fullWidth={fullWidth}
      disabled={disabled || loading}
      onClick={onClick}
      startIcon={loading ? <CircularProgress size={20} color="inherit" /> : startIcon}
      endIcon={!loading ? endIcon : null}
      sx={defaultSx}
      {...otherProps}
    >
      {loading ? 'Loading...' : children}
    </Button>
  );
};

export default CustomButton;