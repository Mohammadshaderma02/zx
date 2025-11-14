// components/FilterSection.js - Enhanced reusable filter component matching the design
import React from 'react';
import {
  Grid,
  TextField,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Typography,
  Autocomplete,
  Box,
  FormHelperText,
  Button,
} from '@mui/material';
import { Search, Clear } from '@mui/icons-material';

const FilterSection = ({ 
  filters = [], 
  showTitle = true, 
  spacing = 3,
  title = "Search / Filter",
  labelPosition = 'outside', // 'top', 'left', 'inside', 'outside'
  labelWidth = 120, // width in pixels when labelPosition is 'left'
  compact = false, // for more compact layout
  showActionButtons = true, // Show clear and search buttons
  onSearch = null, // Function to call when search is clicked
  onClear = null, // Function to call when clear is clicked
  searchButtonText = 'Search',
  clearButtonText = 'Clear',
}) => {
  
  const handleSearch = () => {
    if (onSearch) {
      onSearch();
    }
  };

  const handleClear = () => {
    if (onClear) {
      onClear();
    }
  };

  const renderLabel = (label, required = false, labelId) => {
    if (labelPosition === 'inside') {
      return null; // Label is handled by the input component itself
    }

    return (
      <Typography
        component="label"
        htmlFor={labelId}
        variant="body1"
        sx={{
          fontWeight: 500,
          color: '#1A1C21',
          fontSize: '0.95rem',
          mb: 1,
          display: 'block',
        }}
      >
        {label}
        {required && (
          <span style={{ color: '#f44336', marginLeft: '4px' }}>*</span>
        )}
      </Typography>
    );
  };

  const renderFilterInput = (filter) => {
    const {
      name,
      label,
      value,
      onChange,
      options = [],
      placeholder,
      type = 'select',
      disabled = false,
      required = false,
      width = 'auto',
      minWidth = 'auto',
      maxWidth = 'auto',
      helperText = '',
      error = false,
      size = 'medium',
    } = filter;

    const fieldId = `filter-${name}`;
    const showLabel = labelPosition === 'inside';
    const displayLabel = showLabel ? label : '';

    // Custom styling based on design
    const getFieldStyles = () => {
      const baseStyles = {
        width: width === 'auto' ? '100%' : width,
        minWidth: minWidth !== 'auto' ? minWidth : undefined,
        maxWidth: maxWidth !== 'auto' ? maxWidth : undefined,
      };

      return {
        ...baseStyles,
        '& .MuiOutlinedInput-root': {
          backgroundColor: '#fff',
          borderRadius: '8px',
          '& fieldset': {
            borderColor: '#E0E0E0',
            borderWidth: '1px',
          },
          '&:hover fieldset': {
            borderColor: '#BDBDBD',
          },
          '&.Mui-focused fieldset': {
            borderColor: '#10706E',
            borderWidth: '2px',
          },
          '& .MuiSelect-select': {
            display: 'flex',
            alignItems: 'center',
            minHeight: '20px',
          },
          ...(error && {
            '& fieldset': {
              borderColor: '#f44336',
            },
          }),
        },
        '& .MuiInputLabel-root': {
          color: '#666',
          '&.Mui-focused': {
            color: '#10706E',
          },
          ...(error && {
            color: '#f44336',
          }),
        },
        '& .MuiFormHelperText-root': {
          marginLeft: 0,
          marginTop: '4px',
        },
      };
    };

    const commonProps = {
      id: fieldId,
      fullWidth: true,
      disabled,
      error,
      size,
      sx: getFieldStyles(),
    };

    const renderField = () => {
      switch (type) {
        case 'text':
        case 'email':
        case 'number':
        case 'password':
        case 'date':
          return (
            <TextField
              {...commonProps}
              label={displayLabel}
              name={name}
              type={type}
              value={value}
              onChange={onChange}
              placeholder={placeholder}
              variant="outlined"
              required={required}
              helperText={helperText}
              InputLabelProps={type === 'date' ? { shrink: true } : undefined}
            />
          );

        case 'textarea':
          return (
            <TextField
              {...commonProps}
              label={displayLabel}
              name={name}
              value={value}
              onChange={onChange}
              placeholder={placeholder}
              variant="outlined"
              required={required}
              multiline
              rows={filter.rows || 3}
              helperText={helperText}
            />
          );

        case 'autocomplete':
          return (
            <Box sx={{ width: '100%' }}>
              <Autocomplete
                options={options}
                getOptionLabel={(option) => option.label || option}
                value={options.find(opt => opt.value === value) || null}
                onChange={(event, newValue) => {
                  const syntheticEvent = {
                    target: { value: newValue?.value || '' }
                  };
                  onChange(syntheticEvent);
                }}
                freeSolo={filter.freeSolo !== false}
                multiple={filter.multiple || false}
                disabled={disabled}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    label={displayLabel}
                    placeholder={placeholder}
                    variant="outlined"
                    required={required}
                    error={error}
                    sx={getFieldStyles()}
                    fullWidth
                  />
                )}
              />
              {helperText && (
                <FormHelperText error={error} sx={{ mx: 0, mt: 0.5 }}>
                  {helperText}
                </FormHelperText>
              )}
            </Box>
          );

        case 'select':
        default:
          return (
            <Box sx={{ width: '100%' }}>
              <FormControl {...commonProps}>
                {displayLabel && (
                  <InputLabel 
                    sx={{ 
                      '&.Mui-focused': { color: '#10706E' },
                      ...(error && { color: '#f44336' })
                    }}
                  >
                    {displayLabel}
                    {required && <span style={{ color: '#f44336' }}>*</span>}
                  </InputLabel>
                )}
                <Select
                  label={displayLabel}
                  name={name}
                  value={value}
                  onChange={onChange}
                  displayEmpty
                  sx={{
                    '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
                      borderColor: '#10706E',
                      borderWidth: '2px',
                    },
                    ...(error && {
                      '& .MuiOutlinedInput-notchedOutline': {
                        borderColor: '#f44336',
                      },
                    }),
                  }}
                >
                  <MenuItem value="" sx={{ fontStyle: 'italic', color: '#666' }}>
                    {placeholder || `Select ${label}`}
                  </MenuItem>
                  {options.map((option) => (
                    <MenuItem 
                      key={option.value || option} 
                      value={option.value || option}
                    >
                      {option.label || option}
                    </MenuItem>
                  ))}
                </Select>
              </FormControl>
              {helperText && (
                <FormHelperText error={error} sx={{ mx: 0, mt: 0.5 }}>
                  {helperText}
                </FormHelperText>
              )}
            </Box>
          );
      }
    };

    // Render field with outside label
    return (
      <Box sx={{ width: '100%' }}>
        {renderLabel(label, required, fieldId)}
        {renderField()}
      </Box>
    );
  };

  const getGridItemProps = (filter) => {
    const { columns, width, fullWidth } = filter;
    
    // If fullWidth is explicitly set, use full width
    if (fullWidth) {
      return { xs: 12 };
    }

    // If width is specified, try to calculate appropriate grid size
    if (width && width !== 'auto' && width !== '100%') {
      return { xs: 'auto' };
    }

    // Use custom columns if provided, otherwise default responsive layout
    if (columns) {
      return columns;
    }

    // Default 2x3 layout for 6 filters
    return {
      xs: 12,
      sm: 6,
      md: 4,
    };
  };

  // Split filters for 3x3 layout: 3 filters per row
  const firstRowFilters = filters.slice(0, 3);
  const secondRowFilters = filters.slice(3, 6);

  return (
    <Box>
      {showTitle && (
        <Typography 
          variant="h6" 
          sx={{ 
            fontWeight: 600, 
            color: '#1A1C21', 
            mb: 3,
            fontSize: '1.1rem',
          }}
        >
          🔍 {title}
        </Typography>
      )}
      
      <Grid container spacing={spacing} alignItems="flex-start">
        {/* First row - 3 filters */}
        {firstRowFilters.map((filter) => (
          <Grid 
            item 
            key={filter.name}
            xs={12}
            sm={6}
            md={4}
          >
            {renderFilterInput(filter)}
          </Grid>
        ))}

        {/* Second row - 3 filters */}
        {secondRowFilters.map((filter) => (
          <Grid 
            item 
            key={filter.name}
            xs={12}
            sm={6}
            md={4}
          >
            {renderFilterInput(filter)}
          </Grid>
        ))}

        {/* Third row - Action buttons in the first two columns */}
        {showActionButtons && (
          <>
            {/* Clear button - First column of third row */}
            {onClear && (
              <Grid 
                item 
                xs={12}
                sm={6}
                md={4}
                sx={{
                  display: 'flex',
                  alignItems: 'flex-start',
                  pt: { xs: 2, md: 0 },
                  mt: { xs: 0, md: '32px' }, // Align with the input fields
                }}
              >
                <Button
                  variant="outlined"
                  onClick={handleClear}
                  startIcon={<Clear />}
                  fullWidth
                  sx={{
                    borderColor: '#E0E0E0',
                    color: '#666',
                    backgroundColor: '#F5F5F5',
                    textTransform: 'none',
                    borderRadius: '8px',
                    px: 3,
                    py: 1.2,
                    fontWeight: 500,
                    height: '56px', // Match input field height
                    '&:hover': {
                      borderColor: '#BDBDBD',
                      backgroundColor: '#EEEEEE',
                    },
                  }}
                >
                  {clearButtonText}
                </Button>
              </Grid>
            )}

            {/* Search button - Second column of third row */}
            {onSearch && (
              <Grid 
                item 
                xs={12}
                sm={6}
                md={4}
                sx={{
                  display: 'flex',
                  alignItems: 'flex-start',
                  pt: { xs: 1, md: 0 },
                  mt: { xs: 0, md: '32px' }, // Align with the input fields
                }}
              >
                <Button
                  variant="contained"
                  onClick={handleSearch}
                  startIcon={<Search />}
                  fullWidth
                  sx={{
                    backgroundColor: '#10706E',
                    color: 'white',
                    textTransform: 'none',
                    borderRadius: '8px',
                    px: 3,
                    py: 1.2,
                    fontWeight: 500,
                    height: '56px', // Match input field height
                    '&:hover': {
                      backgroundColor: '#0d5d5b',
                    },
                  }}
                >
                  {searchButtonText}
                </Button>
              </Grid>
            )}

            {/* Empty third column to maintain 3x3 grid */}
            <Grid 
              item 
              xs={12}
              sm={12}
              md={4}
              sx={{ display: { xs: 'none', md: 'block' } }}
            >
              {/* Empty space */}
            </Grid>
          </>
        )}
      </Grid>
    </Box>
  );
};

export default FilterSection;