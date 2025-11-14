import React, { useState } from 'react';
import { Visibility, VisibilityOff } from '@mui/icons-material';
import CustomInput from './CustomInput';

const PasswordInput = ({
  label = 'Password',
  value,
  onChange,
  placeholder = '',
  required = false,
  disabled = false,
  error = false,
  helperText = '',
  sx = {},
  ...otherProps
}) => {
  const [showPassword, setShowPassword] = useState(false);

  const handleTogglePassword = () => {
    setShowPassword((prev) => !prev);
  };

  const handleMouseDownPassword = (event) => {
    event.preventDefault();
  };

  return (
    <CustomInput
      label={label}
      type={showPassword ? 'text' : 'password'}
      value={value}
      onChange={onChange}
      placeholder={placeholder}
      required={required}
      disabled={disabled}
      error={error}
      helperText={helperText}
      endIcon={showPassword ? <VisibilityOff /> : <Visibility />}
      onEndIconClick={handleTogglePassword}
      onMouseDownEndIcon={handleMouseDownPassword}
      sx={sx}
      {...otherProps}
    />
  );
};

export default PasswordInput;