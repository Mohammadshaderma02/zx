// src/theme.js
import { createTheme } from '@mui/material/styles';

const theme = createTheme({
  typography: {
    fontFamily: ['Zain', 'Arial', 'sans-serif'].join(','),
  },
  palette: {
    primary: {
      main: '#0E7074',
    },
  },
});

export default theme;
