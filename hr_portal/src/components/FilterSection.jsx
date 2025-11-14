// components/FilterSection.js
import React from 'react';
import {
  Box,
  Grid,
  Typography,
} from '@mui/material';
import CustomSelect from './CustomSelect';

const FilterSection = ({
  title = "Filters",
  filters = [],
  showTitle = true,
  spacing = 3,
  columns = { xs: 12, sm: 6, md: 4 },
  containerStyle = {},
}) => {
  return (
    <Box sx={{ mb: 4, ...containerStyle }}>
      {/* Section Title */}
      {showTitle && (
        <Typography
          variant="h6"
          sx={{
            fontWeight: 'bold',
            color: '#06424D',
            mb: 3,
          }}
        >
          {title}
        </Typography>
      )}

      {/* Filter Grid */}
      <Grid container spacing={spacing}>
        {filters.map((filter, index) => (
          <Grid 
            item 
            xs={filter.columns?.xs || columns.xs}
            sm={filter.columns?.sm || columns.sm}
            md={filter.columns?.md || columns.md}
            lg={filter.columns?.lg || columns.lg}
            key={filter.name || index}
          >
            <CustomSelect
              label={filter.label}
              value={filter.value}
              onChange={filter.onChange}
              options={filter.options}
              placeholder={filter.placeholder}
              disabled={filter.disabled}
              error={filter.error}
              helperText={filter.helperText}
              required={filter.required}
              size={filter.size}
              labelStyle={filter.labelStyle}
              selectStyle={filter.selectStyle}
            />
          </Grid>
        ))}
      </Grid>
    </Box>
  );
};

export default FilterSection;