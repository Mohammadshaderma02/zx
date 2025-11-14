// components/CustomSelect.js
import React from 'react';
import {
  Box,
  Typography,
  Select,
  MenuItem,
  FormControl,
} from '@mui/material';

const CustomSelect = ({
  label,
  value,
  onChange,
  options = [],
  placeholder = "Select an option",
  disabled = false,
  error = false,
  helperText = "",
  required = false,
  fullWidth = true,
  size = "medium",
  labelStyle = {},
  selectStyle = {},
  ...props
}) => {
  return (
    <Box sx={{ width: fullWidth ? '100%' : 'auto' }}>
      {/* Separated Label */}
      <Typography
        variant="body2"
        sx={{
          fontWeight: 600,
          color: '#06424D',
          mb: 1,
          fontSize: '0.875rem',
          ...labelStyle,
        }}
      >
        {label}
        {required && (
          <span style={{ color: '#f44336', marginLeft: '4px' }}>*</span>
        )}
      </Typography>

      {/* Select Field */}
      <FormControl fullWidth={fullWidth} error={error} size={size}>
        <Select
          value={value}
          onChange={onChange}
          disabled={disabled}
          displayEmpty
          sx={{
            backgroundColor: 'white',
            borderRadius: '8px',
            '& .MuiOutlinedInput-notchedOutline': {
              borderColor: error ? '#f44336' : '#e0e0e0',
              borderWidth: '1px',
            },
            '&:hover .MuiOutlinedInput-notchedOutline': {
              borderColor: error ? '#f44336' : '#06424D',
            },
            '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
              borderColor: error ? '#f44336' : '#06424D',
              borderWidth: '2px',
            },
            '& .MuiSelect-select': {
              padding: '12px 14px',
              fontSize: '0.95rem',
            },
            '&.Mui-disabled': {
              backgroundColor: '#f5f5f5',
            },
            ...selectStyle,
          }}
          {...props}
        >
          {placeholder && (
            <MenuItem value="" disabled>
              <em style={{ color: '#999' }}>{placeholder}</em>
            </MenuItem>
          )}
          {options.map((option) => (
            <MenuItem 
              key={option.value || option} 
              value={option.value || option}
              sx={{
                fontSize: '0.95rem',
                '&:hover': {
                  backgroundColor: 'rgba(6, 66, 77, 0.05)',
                },
                '&.Mui-selected': {
                  backgroundColor: 'rgba(6, 66, 77, 0.1)',
                  '&:hover': {
                    backgroundColor: 'rgba(6, 66, 77, 0.15)',
                  },
                },
              }}
            >
              {option.label || option}
            </MenuItem>
          ))}
        </Select>
      </FormControl>

      {/* Helper Text */}
      {helperText && (
        <Typography
          variant="caption"
          sx={{
            color: error ? '#f44336' : '#666',
            mt: 0.5,
            display: 'block',
            fontSize: '0.75rem',
          }}
        >
          {helperText}
        </Typography>
      )}
    </Box>
  );
};

export default CustomSelect;