import React from 'react';
import { Box, Typography } from '@mui/material';
import Signal0BarIcon from '@mui/icons-material/SignalCellular0Bar';
import Signal2BarIcon from '@mui/icons-material/SignalCellular2Bar';
import Signal4BarIcon from '@mui/icons-material/SignalCellular4Bar';

const levelConfig = {
  Beginner: {
    width: '110px',
    color: '#2E7D32',
    borderColor: '#ACDAAF',
    Icon: Signal0BarIcon,
  },
  Intermediate: {
    width: '134px',
    color: '#E68A00',
    borderColor: '#ECD0A2',
    Icon: Signal2BarIcon,
  },
  Advanced: {
    width: '116px',
    color: '#D32F2F',
    borderColor: '#FBA5A8',
    Icon: Signal4BarIcon,
  },
};

const CustomLabel = ({ level = 'Beginner' }) => {
  const { width, color, borderColor, Icon } = levelConfig[level] || levelConfig.Beginner;

  return (
    <Box
      component="span"
      sx={{
        display: 'inline-flex',
        alignItems: 'center',
        marginLeft:1,
        justifyContent: 'space-between',
        padding: '6px 12px',
        gap: '10px',
        height: '30px',
        width,
        backgroundColor: '#FFFFFF',
        border: `1px solid ${borderColor}`,
        boxSizing: 'border-box',
      }}
    >
      <Typography
        variant="body2"
        component="span"
        sx={{
          fontWeight: 500,
          color,
          fontSize: '14px',
        }}
      >
        {level}
      </Typography>

      <Icon sx={{ color, fontSize: '18px' }} />
    </Box>
  );
};

export default CustomLabel;
