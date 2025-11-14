import React from 'react';
import {
  Box,
  TextField,
  Typography,
  InputAdornment,
  IconButton,
} from '@mui/material';

const CustomInput = ({
  label,
  value,
  onChange,
  type = 'text',
  placeholder = '',
  required = false,
  disabled = false,
  error = false,
  helperText = '',
  fullWidth = true,
  variant = 'outlined',
  endIcon = null,
  onEndIconClick = null,
  sx = {},
  inputProps = {},
  ...otherProps
}) => {
  return (
    <Box sx={{ marginBottom: 3, ...sx }}>
      {/* Custom Label */}
      <Typography
        variant="body1"
        component="label"
        sx={{
          display: 'block',
          marginBottom: 1,
          color: error ? '#d32f2f' : '#666',
          fontWeight: 500,
          fontSize: '0.95rem'
        }}
      >
        {label}
        {required && (
          <Typography
            component="span"
            sx={{ color: '#d32f2f', marginLeft: 0.5 }}
          >
            *
          </Typography>
        )}
      </Typography>

      {/* TextField */}
      <TextField
        fullWidth={fullWidth}
        variant={variant}
        type={type}
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        required={required}
        disabled={disabled}
        error={error}
        helperText={helperText}
        sx={{
          '& .MuiOutlinedInput-root': {
            borderRadius: 2,
            '&:hover fieldset': {
              borderColor: '#0E7074',
            },
            '&.Mui-focused fieldset': {
              borderColor: '#0E7074',
            },
          },
        }}
        InputProps={{
          ...inputProps,
          ...(endIcon && {
            endAdornment: (
              <InputAdornment position="end">
                <IconButton
                  onClick={onEndIconClick}
                  edge="end"
                  disabled={disabled}
                >
                  {endIcon}
                </IconButton>
              </InputAdornment>
            ),
          }),
        }}
        {...otherProps}
      />
    </Box>
  );
};

export default CustomInput;