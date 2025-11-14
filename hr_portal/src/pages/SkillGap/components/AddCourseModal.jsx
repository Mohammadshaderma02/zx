// components/AddCourseModal.js - 3x3 Grid Layout with separated labels
import React, { useState, useEffect } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Button,
  FormControl,
  Select,
  MenuItem,
  Typography,
  Box,
  IconButton,
  CircularProgress,
  Alert,
  Autocomplete,
  FormHelperText,
} from '@mui/material';
import {
  Close as CloseIcon,
  Add as AddIcon,
  Clear as ClearIcon,
} from '@mui/icons-material';
import { useFormik } from 'formik';
import * as Yup from 'yup';

const AddCourseModal = ({ 
  open, 
  onClose, 
  onSubmit, 
  departments = [], 
  areas = [], 
  skills = [], 
  levels = [],
  loading = false 
}) => {
  const [localLoading, setLocalLoading] = useState(false);
  const [error, setError] = useState(null);

  // Validation schema
  const validationSchema = Yup.object({
    courseNo: Yup.string()
      .required('Course number is required')
      .max(50, 'Course number cannot exceed 50 characters')
      .matches(/^[A-Za-z0-9\-_]+$/, 'Course number can only contain letters, numbers, hyphens, and underscores'),
    name: Yup.string()
      .required('Course name is required')
      .max(200, 'Course name cannot exceed 200 characters')
      .min(3, 'Course name must be at least 3 characters'),
    mainDepartment: Yup.string()
      .required('Department is required')
      .max(100, 'Department cannot exceed 100 characters'),
    area: Yup.string()
      .required('Area is required')
      .max(100, 'Area cannot exceed 100 characters'),
    skill: Yup.string()
      .required('Skill is required')
      .max(100, 'Skill cannot exceed 100 characters'),
    level: Yup.string().required('level is required')
      .max(50, 'Level cannot exceed 50 characters'),
    link: Yup.string().required('link is required')
      .url('Please enter a valid URL')
      .max(500, 'Link cannot exceed 500 characters'),
    courseDivision: Yup.string()
      .max(100, 'Course division cannot exceed 100 characters'),
  });

  // Formik form management
  const formik = useFormik({
    initialValues: {
      courseNo: '',
      name: '',
      mainDepartment: '',
      courseDivision: '',
      area: '',
      skill: '',
      level: '',
      link: '',
      description: '', // Added for 9th field
    },
    validationSchema:validationSchema,
    onSubmit: async (values) => {
      try {
        setLocalLoading(true);
        setError(null);
        // Remove description if empty since it's not in the original schema
        const { description, ...submitValues } = values;
        await onSubmit(submitValues);
        formik.resetForm();
      } catch (err) {
        setError(err.message || 'Failed to add course');
      } finally {
        setLocalLoading(false);
      }
    },
  });

  useEffect(() => {
    if (!open) {
      formik.resetForm();
      setError(null);
    }
  }, [open]);

  const handleClose = () => {
    if (!loading && !localLoading) {
      formik.resetForm();
      setError(null);
      onClose();
    }
  };

  const handleClear = () => {
    formik.resetForm({
      values: {
        courseNo: '',
        name: '',
        mainDepartment: '',
        courseDivision: '',
        area: '',
        skill: '',
        level: '',
        link: '',
        description: '',
      },
      errors: {},
      touched: {},
    });
    setError(null);
  };

  const isFormLoading = loading || localLoading;

  // Check if form has any values to determine if Clear button should be enabled
  const hasFormValues = Object.values(formik.values).some(value => value && value.toString().trim() !== '');

  // Common field styling
  const fieldStyles = {
    '& .MuiOutlinedInput-root': {
      '&.Mui-focused fieldset': {
        borderColor: '#06424D',
      },
    },
    '& .MuiInputLabel-root.Mui-focused': {
      color: '#06424D',
    },
  };

  // Render field with label above
  const renderFieldWithLabel = (label, required, field) => (
    <Box sx={{ width: '100%' }}>
      <Typography 
        variant="body2" 
        sx={{ 
          fontWeight: 500, 
          color: '#333', 
          mb: 1,
          display: 'flex',
          alignItems: 'center'
        }}
      >
        {label}
        {required && (
          <span style={{ color: '#f44336', marginLeft: '4px' }}>*</span>
        )}
      </Typography>
      {field}
    </Box>
  );

  return (
    <Dialog 
      open={open} 
      onClose={handleClose}
      maxWidth="lg"
      fullWidth
      PaperProps={{
        sx: {
          borderRadius: '12px',
          width: '90%',
          maxWidth: '900px',
        }
      }}
    >
      <DialogTitle sx={{ 
        borderBottom: '1px solid #e0e0e0',
        backgroundColor: '#f8f9fa',
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        py: 2,
      }}>
        <Typography variant="h6" sx={{ fontWeight: 'bold', color: '#06424D' }}>
          Add New Course
        </Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <IconButton
            onClick={handleClose}
            disabled={isFormLoading}
            size="small"
            sx={{ 
              color: '#666',
              '&:hover': { backgroundColor: 'rgba(0, 0, 0, 0.1)' }
            }}
          >
            <CloseIcon />
          </IconButton>
        </Box>
      </DialogTitle>

      <form onSubmit={formik.handleSubmit}>
        <DialogContent sx={{ py: 4, px: 4 }}>
          {error && (
            <Alert severity="error" sx={{ mb: 3 }}>
              {error}
            </Alert>
          )}

          {/* 3x3 Grid Layout */}
          <Box 
            sx={{ 
              display: 'grid',
              gridTemplateColumns: '1fr 1fr 1fr',
              gap: 3,
              mb: 4,
            }}
          >
            {/* Row 1 */}
            {/* Course Number */}
            <Box>
              {renderFieldWithLabel(
                'Course Number',
                true,
                <TextField
                  name="courseNo"
                  value={formik.values.courseNo}
                  onChange={formik.handleChange}
                  onBlur={formik.handleBlur}
                  error={formik.touched.courseNo && Boolean(formik.errors.courseNo)}
                  disabled={isFormLoading}
                  placeholder="e.g., CS001, HR101"
                  fullWidth
                  size="small"
                  sx={fieldStyles}
                />
              )}
              {formik.touched.courseNo && formik.errors.courseNo && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.courseNo}
                </FormHelperText>
              )}
            </Box>

            {/* Course Name */}
            <Box>
              {renderFieldWithLabel(
                'Course Name',
                true,
                <TextField
                  name="name"
                  value={formik.values.name}
                  onChange={formik.handleChange}
                  onBlur={formik.handleBlur}
                  error={formik.touched.name && Boolean(formik.errors.name)}
                  disabled={isFormLoading}
                  placeholder="Enter course name"
                  fullWidth
                  size="small"
                  sx={fieldStyles}
                />
              )}
              {formik.touched.name && formik.errors.name && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.name}
                </FormHelperText>
              )}
            </Box>

            {/* Department */}
            <Box>
              {renderFieldWithLabel(
                'Department',
                true,
                <Autocomplete
                  options={departments}
                  getOptionLabel={(option) => option.label || option}
                  value={departments.find(dept => dept.value === formik.values.mainDepartment) || null}
                  onChange={(event, newValue) => {
                    formik.setFieldValue('mainDepartment', newValue?.value || newValue || '');
                  }}
                  onInputChange={(event, newInputValue) => {
                    if (newInputValue && !departments.find(dept => dept.value === newInputValue)) {
                      formik.setFieldValue('mainDepartment', newInputValue);
                    }
                  }}
                  onBlur={() => formik.setFieldTouched('mainDepartment', true)}
                  disabled={isFormLoading}
                  freeSolo
                  fullWidth
                  size="small"
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      error={formik.touched.mainDepartment && Boolean(formik.errors.mainDepartment)}
                      placeholder="Select or enter department"
                      sx={fieldStyles}
                    />
                  )}
                />
              )}
              {formik.touched.mainDepartment && formik.errors.mainDepartment && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.mainDepartment}
                </FormHelperText>
              )}
            </Box>

            {/* Row 2 */}
            {/* Course Division */}
            <Box>
              {renderFieldWithLabel(
                'Course Division',
                false,
                <TextField
                  name="courseDivision"
                  value={formik.values.courseDivision}
                  onChange={formik.handleChange}
                  onBlur={formik.handleBlur}
                  error={formik.touched.courseDivision && Boolean(formik.errors.courseDivision)}
                  disabled={isFormLoading}
                  placeholder="Enter division (optional)"
                  fullWidth
                  size="small"
                  sx={fieldStyles}
                />
              )}
              {formik.touched.courseDivision && formik.errors.courseDivision && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.courseDivision}
                </FormHelperText>
              )}
            </Box>

            {/* Area */}
            <Box>
              {renderFieldWithLabel(
                'Area',
                true,
                <Autocomplete
                  options={areas}
                  getOptionLabel={(option) => option.label || option}
                  value={areas.find(area => area.value === formik.values.area) || null}
                  onChange={(event, newValue) => {
                    formik.setFieldValue('area', newValue?.value || newValue || '');
                  }}
                  onInputChange={(event, newInputValue) => {
                    if (newInputValue && !areas.find(area => area.value === newInputValue)) {
                      formik.setFieldValue('area', newInputValue);
                    }
                  }}
                  onBlur={() => formik.setFieldTouched('area', true)}
                  disabled={isFormLoading}
                  freeSolo
                  fullWidth
                  size="small"
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      error={formik.touched.area && Boolean(formik.errors.area)}
                      placeholder="Select or enter area"
                      sx={fieldStyles}
                    />
                  )}
                />
              )}
              {formik.touched.area && formik.errors.area && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.area}
                </FormHelperText>
              )}
            </Box>

            {/* Skill */}
            <Box>
              {renderFieldWithLabel(
                'Skill',
                true,
                <Autocomplete
                  options={skills}
                  getOptionLabel={(option) => option.label || option}
                  value={skills.find(skill => skill.value === formik.values.skill) || null}
                  onChange={(event, newValue) => {
                    formik.setFieldValue('skill', newValue?.value || newValue || '');
                  }}
                  onInputChange={(event, newInputValue) => {
                    if (newInputValue && !skills.find(skill => skill.value === newInputValue)) {
                      formik.setFieldValue('skill', newInputValue);
                    }
                  }}
                  onBlur={() => formik.setFieldTouched('skill', true)}
                  disabled={isFormLoading}
                  freeSolo
                  fullWidth
                  size="small"
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      error={formik.touched.skill && Boolean(formik.errors.skill)}
                      placeholder="Select or enter skill"
                      sx={fieldStyles}
                    />
                  )}
                />
              )}
              {formik.touched.skill && formik.errors.skill && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.skill}
                </FormHelperText>
              )}
            </Box>

            {/* Row 3 */}
            {/* Level */}
            <Box>
              {renderFieldWithLabel(
                'Level',
                false,
                <FormControl 
                  fullWidth 
                  error={formik.touched.level && Boolean(formik.errors.level)}
                  disabled={isFormLoading}
                  size="small"
                >
                  <Select
                    name="level"
                    value={formik.values.level}
                    onChange={formik.handleChange}
                    onBlur={formik.handleBlur}
                    displayEmpty
                    required
                    sx={{
                      '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
                        borderColor: '#06424D',
                      },
                    }}
                  >
                    <MenuItem value=''>
                      <em>Select Level</em>
                    </MenuItem>
                    {levels.map((level) => (
                      <MenuItem key={level.value || level} value={level.value || level}>
                        {level.label || level}
                      </MenuItem>
                    ))}
                  </Select>
                </FormControl>
              )}
              {formik.touched.level && formik.errors.level && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.level}
                </FormHelperText>
              )}
            </Box>

            {/* Course Link */}
            <Box>
              {renderFieldWithLabel(
                'Course Link',
                false,
                <TextField
                  name="link"
                  type="url"
                  value={formik.values.link}
                  onChange={formik.handleChange}
                  onBlur={formik.handleBlur}
                  error={formik.touched.link && Boolean(formik.errors.link)}
                  disabled={isFormLoading}
                  placeholder="https://example.com/course"
                  fullWidth
                  size="small"
                  sx={fieldStyles}
                />
              )}
              {formik.touched.link && formik.errors.link && (
                <FormHelperText error sx={{ mx: 0, mt: 0.5 }}>
                  {formik.errors.link}
                </FormHelperText>
              )}
            </Box>

            {/* Description (9th field) */}
            <Box>
              {renderFieldWithLabel(
                'Description',
                false,
                <TextField
                  name="description"
                  value={formik.values.description}
                  onChange={formik.handleChange}
                  onBlur={formik.handleBlur}
                  disabled={isFormLoading}
                  placeholder="Course description (optional)"
                  fullWidth
                  size="small"
                  multiline
                  rows={2}
                  sx={fieldStyles}
                />
              )}
            </Box>
          </Box>
          
          {/* Course Information Summary */}
          {(formik.values.courseNo || formik.values.name) && (
            <Box sx={{ 
              mt: 4, 
              p: 3, 
              backgroundColor: '#f8f9fa', 
              borderRadius: '8px',
              border: '1px solid #e0e0e0'
            }}>
              <Typography variant="subtitle2" sx={{ fontWeight: 'bold', mb: 1.5, color: '#06424D' }}>
                Course Preview:
              </Typography>
              
              {(formik.values.courseNo || formik.values.name) && (
                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                  <strong>Course:</strong> {formik.values.courseNo && `${formik.values.courseNo} - `}{formik.values.name}
                </Typography>
              )}
              
              {formik.values.mainDepartment && (
                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                  <strong>Department:</strong> {formik.values.mainDepartment}
                  {formik.values.courseDivision && ` | Division: ${formik.values.courseDivision}`}
                </Typography>
              )}
              
              {(formik.values.area || formik.values.skill) && (
                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                  {formik.values.area && <><strong>Area:</strong> {formik.values.area}</>}
                  {formik.values.area && formik.values.skill && ' | '}
                  {formik.values.skill && <><strong>Skill:</strong> {formik.values.skill}</>}
                  {formik.values.level && ` | Level: ${formik.values.level}`}
                </Typography>
              )}
              
              {formik.values.link && (
                <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                  <strong>Link:</strong> <a href={formik.values.link} target="_blank" rel="noopener noreferrer" style={{ color: '#06424D' }}>
                    {formik.values.link}
                  </a>
                </Typography>
              )}

              {formik.values.description && (
                <Typography variant="body2" color="text.secondary">
                  <strong>Description:</strong> {formik.values.description}
                </Typography>
              )}
            </Box>
          )}

          {/* Validation Summary */}
          {Object.keys(formik.errors).length > 0 && formik.submitCount > 0 && (
            <Alert severity="warning" sx={{ mt: 3 }}>
              <Typography variant="body2" sx={{ fontWeight: 'bold', mb: 1 }}>
                Please fix the validation errors above.
              </Typography>
            </Alert>
          )}
        </DialogContent>

        <DialogActions sx={{ 
          borderTop: '1px solid #e0e0e0',
          backgroundColor: '#f8f9fa',
          px: 4,
          py: 2.5,
          gap: 2,
          justifyContent: 'space-between',
        }}>
          <Typography variant="caption" color="text.secondary">
            Fields marked with * are required
          </Typography>
          
          <Box sx={{ display: 'flex', gap: 2 }}>
            <Button
              onClick={handleClose}
              disabled={isFormLoading}
              sx={{
                color: '#666',
                textTransform: 'none',
                borderRadius: '8px',
                px: 3,
                '&:hover': { backgroundColor: '#f5f5f5' },
              }}
            >
              Cancel
            </Button>

            <Button
              onClick={handleClear}
              disabled={isFormLoading || !hasFormValues}
              sx={{
                color: '#06424D',
                textTransform: 'none',
                borderRadius: '8px',
                px: 3,
                '&:hover': { backgroundColor: 'rgba(6, 66, 77, 0.05)' },
                '&:disabled': { color: '#ccc' },
              }}
            >
              Clear Form
            </Button>
            
            <Button
              type="submit"
              variant="contained"
              disabled={isFormLoading || !formik.isValid || !formik.dirty}
              startIcon={isFormLoading ? <CircularProgress size={16} /> : <AddIcon />}
              sx={{
                backgroundColor: '#06424D',
                textTransform: 'none',
                borderRadius: '8px',
                px: 4,
                fontWeight: 500,
                minWidth: '140px',
                '&:hover': { backgroundColor: '#054a57' },
                '&:disabled': { backgroundColor: '#e0e0e0', color: '#999' },
              }}
            >
              {isFormLoading ? 'Adding...' : 'Add Course'}
            </Button>
          </Box>
        </DialogActions>
      </form>
    </Dialog>
  );
};

export default AddCourseModal;