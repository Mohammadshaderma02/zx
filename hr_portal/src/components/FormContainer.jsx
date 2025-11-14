import React from 'react';
import {
  Box,
  Paper,
  Typography,
} from '@mui/material';

const FormContainer = ({
  title,
  children,
  onSubmit,
  maxWidth = 'sm',
  elevation = 15,
  sx = {},
  ...otherProps
}) => {
  return (
    <Paper
      elevation={elevation}
      sx={{
        padding: 4,
        borderRadius: 3,
        backgroundColor: 'white',
        ...sx,
      }}
      {...otherProps}
    >
      {title && (
        <Typography
          variant="h4"
          component="h2"
          sx={{
            textAlign: 'center',
            marginBottom: 3,
            color: '#333',
            fontWeight: 600,
          }}
        >
          {title}
        </Typography>
      )}

      <Box component="form" onSubmit={onSubmit}>
        {children}
      </Box>
    </Paper>
  );
};

export default FormContainer;