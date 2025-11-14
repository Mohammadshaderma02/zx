// components/CoursesTab.js - Complete implementation with CSV import/export
import React, { useState, useEffect, useCallback, useRef } from 'react';
import {
  Box,
  Typography,
  Button,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Checkbox,
  Chip,
  IconButton,
  Pagination,
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Select,
  MenuItem,
  FormControl,
  CircularProgress,
  Alert,
  Snackbar,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  LinearProgress,
  Grid,
  Card,
  CardContent,
  List,
  ListItem,
  ListItemText,
  Divider,
} from '@mui/material';
import {
  ExpandMore as ExpandMoreIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  Search as SearchIcon,
  Clear as ClearIcon,
  Refresh as RefreshIcon,
  Download as DownloadIcon,
  Upload as UploadIcon,
  CloudUpload as CloudUploadIcon,
  GetApp as GetAppIcon,
  CheckCircle as CheckCircleIcon,
  Error as ErrorIcon,
  Warning as WarningIcon,
  Info as InfoIcon,
} from '@mui/icons-material';
import FilterSection from './FilterSection';
import AddCourseModal from './AddCourseModal';
import EditCourseModal from './EditCourseModal';
import api from '../../../services/api'; // Custom axios

const CoursesTab = () => {
  // State management
  const [courses, setCourses] = useState([]);
  const [selectedCourses, setSelectedCourses] = useState(new Set());
  const [filterExpanded, setFilterExpanded] = useState(false);
  const [addCourseOpen, setAddCourseOpen] = useState(false);
  const [editCourseOpen, setEditCourseOpen] = useState(false);
  const [editingCourse, setEditingCourse] = useState(null);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [deletingCourse, setDeletingCourse] = useState(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [success, setSuccess] = useState(null);
  
  // Pagination state
  const [currentPage, setCurrentPage] = useState(1);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  
  // Filter states
  const [filters, setFilters] = useState({
    courseNo: '',
    mainDepartment: '',
    courseDivision: '',
    area: '',
    skill: '',
    level: '',
    name: '',
  });

  // Metadata options
  const [departments, setDepartments] = useState([]);
  const [areas, setAreas] = useState([]);
  const [skills, setSkills] = useState([]);
  const [levels, setLevels] = useState([]);
  const [divisions, setDivisions] = useState([]);
  const [loadingMetadata, setLoadingMetadata] = useState(true);

  // CSV Import/Export state
  const [importDialogOpen, setImportDialogOpen] = useState(false);
  const [importFile, setImportFile] = useState(null);
  const [importLoading, setImportLoading] = useState(false);
  const [importProgress, setImportProgress] = useState(0);
  const [importResults, setImportResults] = useState(null);
  const [previewResults, setPreviewResults] = useState(null);
  const [showPreview, setShowPreview] = useState(false);
  const [downloadLoading, setDownloadLoading] = useState(false);
  const fileInputRef = useRef(null);

  // Level colors mapping
  const getLevelColor = (level) => {
    const levelColors = {
      'Basic level': '#007B401C',
      'Intermediate level': '#D47B121A',
      'Intermediate Level': '#D47B121A',
      'Advanced level': '#DE061D1A',
            'Beginner': '#007B401C',
      'Intermediate': '#D47B121A',
       'Advanced': '#DE061D1A',
    };
    return levelColors[level] || '#D47B121A';
  };

  const getLevelTextColor = (level) => {
    const levelColors = {
      'Beginner': '#007B40',
      'Basic level': '#007B40',
      'Intermediate level': '#D47B12',
      'Intermediate Level': '#D47B12',
      'Advanced level': '#D61328',
      'Beginner': '#007B40',
      'Intermediate': '#D47B12',
      'Advanced': '#D61328',
    };
    return levelColors[level] || '#D47B12';
  };

  // Load metadata (departments, areas, skills, levels)
  const loadMetadata = useCallback(async () => {
    try {
      setLoadingMetadata(true);
      const [deptRes, areasRes, skillsRes, levelsRes,GetCourseDivisionRes] = await Promise.all([
        api.get('/skillgap/courses/departments'),
        api.get('/skillgap/courses/areas'),
        api.get('/skillgap/courses/skills'),
        api.get('/skillgap/courses/levels'),
        api.get('/SkillGap/courses/GetCourseDivision'),
      ]);

      if (deptRes.data.success) {
        setDepartments(deptRes.data.data.map(dept => ({ value: dept, label: dept })));
      }
      if (areasRes.data.success) {
        setAreas(areasRes.data.data.map(area => ({ value: area, label: area })));
      }
      if (skillsRes.data.success) {
        setSkills(skillsRes.data.data.map(skill => ({ value: skill, label: skill })));
      }
      if (levelsRes.data.success) {
        setLevels(levelsRes.data.data.map(level => ({ value: level, label: level })));
      }
      if (GetCourseDivisionRes.data.success) {
        setDivisions(GetCourseDivisionRes.data.data.map(Division => ({ value: Division, label: Division })));
      }
    } catch (error) {
      console.error('Error loading metadata:', error);
      setError('Failed to load filter options');
    } finally {
      setLoadingMetadata(false);
    }
  }, []);

  // Load courses with search and pagination
  const loadCourses = useCallback(async (page = currentPage, pageSize = rowsPerPage, searchFilters = filters) => {
    try {
      setLoading(true);
      setError(null);

      // Prepare search request
      const searchRequest = {
        pageNumber: page,
        pageSize: pageSize,
        ...Object.fromEntries(
          Object.entries(searchFilters).filter(([_, value]) => value !== '')
        )
      };

      const response = await api.post('/skillgap/courses/search', searchRequest);
      
      if (response.data.success) {
        const { courses: coursesData, totalCount: total, totalPages: pages } = response.data.data;
        setCourses(coursesData);
        setTotalCount(total);
        setTotalPages(pages);
      } else {
        setError(response.data.message || 'Failed to load courses');
      }
    } catch (error) {
      console.error('Error loading courses:', error);
      setError('Failed to load courses. Please try again.');
    } finally {
      setLoading(false);
    }
  }, [currentPage, rowsPerPage, filters]);

  // Initial load
  useEffect(() => {
    loadMetadata();
  }, [loadMetadata]);

  useEffect(() => {
    if (!loadingMetadata) {
      loadCourses();
    }
  }, [loadCourses, loadingMetadata]);

  // Handle course selection
  const handleSelectCourse = (courseId) => {
    setSelectedCourses(prev => {
      const newSelected = new Set(prev);
      if (newSelected.has(courseId)) {
        newSelected.delete(courseId);
      } else {
        newSelected.add(courseId);
      }
      return newSelected;
    });
  };

  const handleSelectAll = (event) => {
    if (event.target.checked) {
      setSelectedCourses(new Set(courses.map(course => course.id)));
    } else {
      setSelectedCourses(new Set());
    }
  };

  // Handle filter changes
  const handleFilterChange = (field) => (event) => {
    setFilters(prev => ({
      ...prev,
      [field]: event.target.value
    }));
  };

  const clearFilters = () => {
    setFilters({
      courseNo: '',
      mainDepartment: '',
      courseDivision: '',
      area: '',
      skill: '',
      level: '',
      name: '',
    });
    setCurrentPage(1);
  };

  const handleSearch = () => {
    setCurrentPage(1);
    setSelectedCourses(new Set());
    loadCourses(1, rowsPerPage, filters);
  };

  // Handle pagination
  const handlePageChange = (event, value) => {
    setCurrentPage(value);
    setSelectedCourses(new Set());
    loadCourses(value, rowsPerPage, filters);
  };

  const handleRowsPerPageChange = (event) => {
    const newRowsPerPage = event.target.value;
    setRowsPerPage(newRowsPerPage);
    setCurrentPage(1);
    setSelectedCourses(new Set());
    loadCourses(1, newRowsPerPage, filters);
  };

  // CRUD operations
  const handleAddCourse = async (courseData) => {
    try {
      setLoading(true);
      courseData = {
        ...courseData,
        courseName: courseData?.name
      }
      const response = await api.post('/skillgap/courses', courseData);
      
      if (response.data.success) {
        setSuccess('Course added successfully');
        setAddCourseOpen(false);
        loadCourses(); // Reload courses
        loadMetadata(); // Reload metadata in case new options were added
      } else {
        setError(response.data.message || 'Failed to add course');
      }
    } catch (error) {
      console.error('Error adding course:', error);
      setError(error.response?.data?.message || 'Failed to add course');
    } finally {
      setLoading(false);
    }
  };

  const handleEditCourse = (course) => {
    setEditingCourse(course);
    setEditCourseOpen(true);
  };

  const handleUpdateCourse = async (courseData) => {
    try {
      setLoading(true);
      const response = await api.put(`/skillgap/courses/${courseData.id}`, courseData);
      
      if (response.data.success) {
        setSuccess('Course updated successfully');
        setEditCourseOpen(false);
        setEditingCourse(null);
        loadCourses(); // Reload courses
        loadMetadata(); // Reload metadata in case options changed
      } else {
        setError(response.data.message || 'Failed to update course');
      }
    } catch (error) {
      console.error('Error updating course:', error);
      setError(error.response?.data?.message || 'Failed to update course');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteCourse = (course) => {
    setDeletingCourse(course);
    setDeleteDialogOpen(true);
  };

  const confirmDeleteCourse = async () => {
    try {
      setLoading(true);
      const response = await api.delete(`/skillgap/courses/${deletingCourse.id}`);
      
      if (response.data.success) {
        setSuccess('Course deleted successfully');
        setDeleteDialogOpen(false);
        setDeletingCourse(null);
        loadCourses(); // Reload courses
        loadMetadata(); // Reload metadata
      } else {
        setError(response.data.message || 'Failed to delete course');
      }
    } catch (error) {
      console.error('Error deleting course:', error);
      setError(error.response?.data?.message || 'Failed to delete course');
    } finally {
      setLoading(false);
    }
  };

  const handleBulkDelete = () => {
    setBulkDeleteDialogOpen(true);
  };

  const confirmBulkDelete = async () => {
    try {
      setLoading(true);
      const deletePromises = Array.from(selectedCourses).map(courseId =>
        api.delete(`/skillgap/courses/${courseId}`)
      );
      
      const results = await Promise.allSettled(deletePromises);
      const successful = results.filter(result => result.status === 'fulfilled').length;
      const failed = results.filter(result => result.status === 'rejected').length;
      
      if (successful > 0) {
        setSuccess(`Successfully deleted ${successful} course(s)${failed > 0 ? `. ${failed} failed.` : ''}`);
        setSelectedCourses(new Set());
        setBulkDeleteDialogOpen(false);
        loadCourses(); // Reload courses
        loadMetadata(); // Reload metadata
      } else {
        setError('Failed to delete selected courses');
      }
    } catch (error) {
      console.error('Error in bulk delete:', error);
      setError('Failed to delete selected courses');
    } finally {
      setLoading(false);
    }
  };

  const clearSelection = () => {
    setSelectedCourses(new Set());
  };

  const handleRefresh = () => {
    setSelectedCourses(new Set());
    loadCourses();
    loadMetadata();
  };

  // CSV Import/Export Functions
  const handleDownloadTemplate = async () => {
    try {
      setDownloadLoading(true);
      const response = await api.get('/skillgap/courses/download-template', {
        responseType: 'blob',
      });

      // Create blob link to download
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      
      // Try to get filename from response headers
      const contentDisposition = response.headers['content-disposition'];
      let filename = 'Course_Template.csv';
      if (contentDisposition) {
        const filenameMatch = contentDisposition.match(/filename="(.+)"/);
        if (filenameMatch) {
          filename = filenameMatch[1];
        }
      }
      
      link.setAttribute('download', filename);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);

      setSuccess('Template downloaded successfully');
    } catch (error) {
      console.error('Error downloading template:', error);
      setError('Failed to download template. Please try again.');
    } finally {
      setDownloadLoading(false);
    }
  };

  const handleFileSelect = (event) => {
    const file = event.target.files[0];
    if (file) {
      if (file.type !== 'text/csv' && !file.name.endsWith('.csv')) {
        setError('Please select a CSV file');
        return;
      }
      
      if (file.size > 10 * 1024 * 1024) { // 10MB limit
        setError('File size cannot exceed 10MB');
        return;
      }
      
      setImportFile(file);
      setImportResults(null);
      setPreviewResults(null);
      setShowPreview(false);
    }
  };

  const handlePreviewImport = async () => {
    if (!importFile) {
      setError('Please select a file first');
      return;
    }

    try {
      setImportLoading(true);
      setImportProgress(25);

      const formData = new FormData();
      formData.append('file', importFile);

      const response = await api.post('/skillgap/courses/preview-import', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });

      setImportProgress(100);

      if (response.data.success) {
        setPreviewResults(response.data.data);
        setShowPreview(true);
        setSuccess('File preview completed successfully');
      } else {
        setError(response.data.message || 'Failed to preview file');
      }
    } catch (error) {
      console.error('Error previewing import:', error);
      setError(error.response?.data?.message || 'Failed to preview file');
    } finally {
      setImportLoading(false);
      setImportProgress(0);
    }
  };

  const handleImportCourses = async () => {
    if (!importFile) {
      setError('Please select a file first');
      return;
    }

    try {
      setImportLoading(true);
      setImportProgress(10);

      const formData = new FormData();
      formData.append('file', importFile);

      // Simulate progress updates
      const progressInterval = setInterval(() => {
        setImportProgress(prev => Math.min(prev + 10, 90));
      }, 500);

      const response = await api.post('/skillgap/courses/bulk-import', formData, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });

      clearInterval(progressInterval);
      setImportProgress(100);

      if (response.data.success) {
        setImportResults(response.data.data);
        setSuccess(`Import completed! ${response.data.data.successCount} courses imported successfully.`);
        
        // Refresh the courses list
        loadCourses();
        loadMetadata();
        
        // Reset file input
        setImportFile(null);
        if (fileInputRef.current) {
          fileInputRef.current.value = '';
        }
      } else {
        setError(response.data.message || 'Import failed');
        if (response.data.data) {
          setImportResults(response.data.data);
        }
      }
    } catch (error) {
      console.error('Error importing courses:', error);
      setError(error.response?.data?.message || 'Failed to import courses');
    } finally {
      setImportLoading(false);
      setImportProgress(0);
    }
  };

  const resetImport = () => {
    setImportFile(null);
    setImportResults(null);
    setPreviewResults(null);
    setShowPreview(false);
    setImportProgress(0);
    if (fileInputRef.current) {
      fileInputRef.current.value = '';
    }
  };

  const renderImportResults = (results) => {
    if (!results) return null;

    const hasErrors = results.errors && results.errors.length > 0;
    const hasWarnings = results.warnings && results.warnings.length > 0;

    return (
      <Box sx={{ mt: 3 }}>
        <Typography variant="h6" gutterBottom>
          Import Results
        </Typography>
        
        {/* Statistics */}
        <Grid container spacing={2} sx={{ mb: 3 }}>
          <Grid item xs={6} md={3}>
            <Card>
              <CardContent sx={{ textAlign: 'center', py: 2 }}>
                <Typography variant="h4" sx={{ color: '#2196f3', fontWeight: 'bold' }}>
                  {results.totalProcessed || 0}
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Total Processed
                </Typography>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={6} md={3}>
            <Card>
              <CardContent sx={{ textAlign: 'center', py: 2 }}>
                <Typography variant="h4" sx={{ color: '#4caf50', fontWeight: 'bold' }}>
                  {results.successCount || 0}
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Successful
                </Typography>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={6} md={3}>
            <Card>
              <CardContent sx={{ textAlign: 'center', py: 2 }}>
                <Typography variant="h4" sx={{ color: '#f44336', fontWeight: 'bold' }}>
                  {results.failureCount || 0}
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Failed
                </Typography>
              </CardContent>
            </Card>
          </Grid>
          <Grid item xs={6} md={3}>
            <Card>
              <CardContent sx={{ textAlign: 'center', py: 2 }}>
                <Typography variant="h4" sx={{ color: '#ff9800', fontWeight: 'bold' }}>
                  {results.successRate || 0}%
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Success Rate
                </Typography>
              </CardContent>
            </Card>
          </Grid>
        </Grid>

        {/* Processing Time */}
        {results.processingTimeFormatted && (
          <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
            Processing time: {results.processingTimeFormatted}
          </Typography>
        )}

        {/* Errors */}
        {hasErrors && (
          <Card sx={{ mb: 2, border: '1px solid #f44336' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <ErrorIcon sx={{ color: '#f44336', mr: 1 }} />
                <Typography variant="h6" sx={{ color: '#f44336' }}>
                  Errors ({results.errors.length})
                </Typography>
              </Box>
              <List dense>
                {results.errors.slice(0, 10).map((error, index) => (
                  <ListItem key={index} sx={{ py: 0.5 }}>
                    <ListItemText 
                      primary={error}
                      primaryTypographyProps={{ variant: 'body2' }}
                    />
                  </ListItem>
                ))}
                {results.errors.length > 10 && (
                  <ListItem sx={{ py: 0.5 }}>
                    <ListItemText 
                      primary={`... and ${results.errors.length - 10} more errors`}
                      primaryTypographyProps={{ variant: 'body2', fontStyle: 'italic' }}
                    />
                  </ListItem>
                )}
              </List>
            </CardContent>
          </Card>
        )}

        {/* Warnings */}
        {hasWarnings && (
          <Card sx={{ mb: 2, border: '1px solid #ff9800' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                <WarningIcon sx={{ color: '#ff9800', mr: 1 }} />
                <Typography variant="h6" sx={{ color: '#ff9800' }}>
                  Warnings ({results.warnings.length})
                </Typography>
              </Box>
              <List dense>
                {results.warnings.slice(0, 5).map((warning, index) => (
                  <ListItem key={index} sx={{ py: 0.5 }}>
                    <ListItemText 
                      primary={warning}
                      primaryTypographyProps={{ variant: 'body2' }}
                    />
                  </ListItem>
                ))}
                {results.warnings.length > 5 && (
                  <ListItem sx={{ py: 0.5 }}>
                    <ListItemText 
                      primary={`... and ${results.warnings.length - 5} more warnings`}
                      primaryTypographyProps={{ variant: 'body2', fontStyle: 'italic' }}
                    />
                  </ListItem>
                )}
              </List>
            </CardContent>
          </Card>
        )}
      </Box>
    );
  };

  // Filter configuration
  const filterConfig = [
    // First row filters (3 filters)
    {
      name: 'mainDepartment',
      label: 'Department',
      value: filters.mainDepartment,
      onChange: handleFilterChange('mainDepartment'),
      options: departments,
      placeholder: 'Select Department',
      type: 'select',
    },
    {
      name: 'courseDivision',
      label: 'Division',
      value: filters.courseDivision,
      onChange: handleFilterChange('courseDivision'),
      options: divisions, // Add divisions endpoint if available
      placeholder: 'Select Division',
      type: 'select',
    },
    {
      name: 'area', // This would be "Main Competencies" based on the image
      label: 'Main Competencies',
      value: filters.area,
      onChange: handleFilterChange('area'),
      options: areas,
      placeholder: 'Select Main Competencies',
      type: 'select',
    },
    // Second row filters (3 filters)
    {
      name: 'skill',
      label: 'Skill',
      value: filters.skill,
      onChange: handleFilterChange('skill'),
      options: skills,
      placeholder: 'Select Skill',
      type: 'select',
    },
    {
      name: 'level',
      label: 'Course Level',
      value: filters.level,
      onChange: handleFilterChange('level'),
      options: levels,
      placeholder: 'Select Course Level',
      type: 'select',
    },
    {
      name: 'courseNo',
      label: 'Course Number',
      value: filters.courseNo,
      onChange: handleFilterChange('courseNo'),
      placeholder: 'Enter Course Number',
      type: 'text',
    },
  ];

  const isAllSelected = selectedCourses.size === courses.length && courses.length > 0;
  const isIndeterminate = selectedCourses.size > 0 && selectedCourses.size < courses.length;

  return (
    <Box>
      {/* Header with Add Course Button and Import/Export buttons */}
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h5" sx={{ fontWeight: 'bold', color: '#06424D' }}>
          Courses 
        </Typography>
        <Box sx={{ display: 'flex', gap: 2 }}>
          {/* Download Template Button */}
          <Button
            variant="outlined"
            onClick={handleDownloadTemplate}
            startIcon={downloadLoading ? <CircularProgress size={16} /> : <GetAppIcon />}
            disabled={downloadLoading}
            sx={{
              borderColor: '#10706E',
              color: '#10706E',
              textTransform: 'none',
              borderRadius: '8px',
              '&:hover': {
                borderColor: '#054a57',
                backgroundColor: 'rgba(16, 112, 110, 0.05)',
              },
            }}
          >
            {downloadLoading ? 'Downloading...' : 'Download Template'}
          </Button>

          {/* Import Courses Button */}
          <Button
            variant="outlined"
            onClick={() => setImportDialogOpen(true)}
            startIcon={<CloudUploadIcon />}
            disabled={loading}
            sx={{
              borderColor: '#2196f3',
              color: '#2196f3',
              textTransform: 'none',
              borderRadius: '8px',
              '&:hover': {
                borderColor: '#1976d2',
                backgroundColor: 'rgba(33, 150, 243, 0.05)',
              },
            }}
          >
            Import Courses
          </Button>

          <Button
            variant="outlined"
            onClick={handleRefresh}
            startIcon={<RefreshIcon />}
            disabled={loading}
            sx={{
              borderColor: '#06424D',
              color: '#06424D',
              textTransform: 'none',
              borderRadius: '8px',
              '&:hover': {
                borderColor: '#054a57',
                backgroundColor: 'rgba(6, 66, 77, 0.05)',
              },
            }}
          >
            Refresh
          </Button>
          <Button
            variant="contained"
            onClick={() => setAddCourseOpen(true)}
            disabled={loading}
            sx={{
              backgroundColor: '#10706E',
              borderRadius: '8px',
              textTransform: 'none',
              fontWeight: 500,
              px: 3,
              '&:hover': {
                backgroundColor: '#054a57',
              },
            }}
          >
            Add Course +
          </Button>
        </Box>
      </Box>

      {/* Search/Filter Accordion */}
      <Accordion 
        expanded={filterExpanded} 
        onChange={() => setFilterExpanded(!filterExpanded)}
        sx={{ 
          mb: 3, 
          border: '1px solid #e0e0e0', 
          '&:before': { display: 'none' },
          boxShadow: 'none',
        }}
      >
        <AccordionSummary 
          expandIcon={<ExpandMoreIcon />}
          sx={{
            backgroundColor: '#f8f9fa',
            '&:hover': {
              backgroundColor: '#e9ecef',
            },
          }}
        >
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <SearchIcon sx={{ color: '#06424D' }} />
            <Typography sx={{ fontWeight: 500, color: '#06424D' }}>
              Search / Filter
            </Typography>
          </Box>
        </AccordionSummary>
        <AccordionDetails sx={{ pt: 3 }}>
          {loadingMetadata ? (
            <Box sx={{ display: 'flex', justifyContent: 'center', py: 3 }}>
              <CircularProgress size={24} />
            </Box>
          ) : (
            <FilterSection
              filters={filterConfig}
              showTitle={false}
              spacing={3}
              showActionButtons={true}
              onSearch={handleSearch}
              onClear={clearFilters}
              actionButtonsPosition="inline"
              searchButtonText="Search"
              clearButtonText="Clear"
              labelPosition="outside"
            />
          )}
        </AccordionDetails>
      </Accordion>

      {/* Action Buttons */}
      <Box sx={{ display: 'flex', gap: 2, mb: 3 }}>
        <Button
          variant="outlined"
          color="error"
          startIcon={<DeleteIcon />}
          disabled={selectedCourses.size === 0 || loading}
          onClick={handleBulkDelete}
          sx={{
            borderColor: '#f44336',
            color: '#f44336',
            textTransform: 'none',
            borderRadius: '8px',
            '&:hover': {
              borderColor: '#d32f2f',
              backgroundColor: 'rgba(244, 67, 54, 0.05)',
            },
            '&:disabled': {
              borderColor: '#e0e0e0',
              color: '#999',
            },
          }}
        >
          Delete Selected ({selectedCourses.size})
        </Button>
        <Button
          variant="outlined"
          disabled={selectedCourses.size === 0}
          onClick={clearSelection}
          sx={{
            borderColor: '#e0e0e0',
            color: '#666',
            textTransform: 'none',
            borderRadius: '8px',
            '&:hover': {
              borderColor: '#999',
              backgroundColor: '#f5f5f5',
            },
            '&:disabled': {
              borderColor: '#e0e0e0',
              color: '#999',
            },
          }}
        >
          Clear Selection
        </Button>
      </Box>

      {/* Results Summary */}
      <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
        {loading ? (
          'Loading...'
        ) : (
          <>
            Showing {((currentPage - 1) * rowsPerPage) + 1}-{Math.min(currentPage * rowsPerPage, totalCount)} of {totalCount} courses
            {selectedCourses.size > 0 && ` (${selectedCourses.size} selected)`}
          </>
        )}
      </Typography>

      {/* Loading indicator */}
      {loading && (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 3 }}>
          <CircularProgress />
        </Box>
      )}

      {/* Courses Table */}
      <TableContainer component={Paper} sx={{ border: '1px solid #e0e0e0', borderRadius: '8px' }}>
        <Table>
          <TableHead sx={{ backgroundColor: '#f8f9fa'}}>
            <TableRow >
              <TableCell padding="checkbox">
                <Checkbox
                  indeterminate={isIndeterminate}
                  checked={isAllSelected}
                  onChange={handleSelectAll}
                  disabled={loading || courses.length === 0}
                  sx={{ color: '#10706E', '&.Mui-checked': { color: '#10706E' } }}
                />
              </TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Course No</TableCell>
              <TableCell  sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Course Name</TableCell>
              <TableCell  sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Department</TableCell>
              <TableCell  sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Area</TableCell>
              <TableCell  sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Skill</TableCell>
              <TableCell  sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Level</TableCell>
              <TableCell  sx={{ fontWeight: '800', color: '#1A1C21',fontSize:"17px"  }}>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {!loading && courses.length === 0 ? (
              <TableRow>
                <TableCell colSpan={8} sx={{ textAlign: 'center', py: 4 }}>
                  <Typography color="text.secondary">
                    No courses found matching your criteria
                  </Typography>
                </TableCell>
              </TableRow>
            ) : (
              courses.map((course) => (
                <TableRow 
                  key={course.id}
                  sx={{ 
                    '&:hover': { backgroundColor: '#f8f9fa' },
                    backgroundColor: selectedCourses.has(course.id) ? 'rgba(6, 66, 77, 0.05)' : 'transparent'
                  }}
                >
                  <TableCell padding="checkbox">
                    <Checkbox
                      checked={selectedCourses.has(course.id)}
                      onChange={() => handleSelectCourse(course.id)}
                      sx={{ color: '#06424D', '&.Mui-checked': { color: '#06424D' } }}
                    />
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2" sx={{ fontWeight: 400,fontSize:"16px" }}>
                      {course.courseNo}
                    </Typography>
                  </TableCell>
                  <TableCell sx={{ maxWidth: 200 ,fontWeight: 400,fontSize:"16px"}}>
                    <Typography variant="body2" sx={{ 
                      overflow: 'hidden',
                      textOverflow: 'ellipsis',
                      whiteSpace: 'nowrap'
                    }}>
                      {course.name}
                    </Typography>
                  </TableCell>
                  <TableCell>{course.mainDepartment}</TableCell>
                  <TableCell sx={{ maxWidth: 150 ,fontWeight: 400,fontSize:"16px"}}>
                    <Typography variant="body2" sx={{ 
                      overflow: 'hidden',
                      textOverflow: 'ellipsis',
                      whiteSpace: 'nowrap'
                    }}>
                      {course.area}
                    </Typography>
                  </TableCell>
                  <TableCell sx={{ maxWidth: 150,fontWeight: 400,fontSize:"16px" }}>
                    <Typography variant="body2" sx={{ 
                      overflow: 'hidden',
                      textOverflow: 'ellipsis',
                      whiteSpace: 'nowrap'
                    }}>
                      {course.skill}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Chip
                      label={course.level}
                      size="small"
                      sx={{
                        backgroundColor: getLevelColor(course.level),
                        paddingRight:'23.46px',
                        paddingLeft:"23.46px",
                        paddingTop:"20px",
                        paddingBottom:"20px",
                        color: getLevelTextColor(course.level),
                        fontWeight: 'bold',
                        fontSize: '15px',
                      }}
                    />
                  </TableCell>
                  <TableCell>
                    <Box sx={{ display: 'flex', gap: 1 }}>
                      <IconButton
                        size="small"
                        onClick={() => handleEditCourse(course)}
                        disabled={loading}
                        sx={{ 
                          color: '#06424D',
                          '&:hover': {
                            backgroundColor: 'rgba(6, 66, 77, 0.1)'
                          }
                        }}
                      >
                        <EditIcon fontSize="small" />
                      </IconButton>
                      <IconButton
                        size="small"
                        onClick={() => handleDeleteCourse(course)}
                        disabled={loading}
                        sx={{ 
                          color: '#f44336',
                          '&:hover': {
                            backgroundColor: 'rgba(244, 67, 54, 0.1)'
                          }
                        }}
                      >
                        <DeleteIcon fontSize="small" />
                      </IconButton>
                    </Box>
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Pagination */}
      {!loading && totalPages > 1 && (
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mt: 3 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
            <Typography variant="body2" color="text.secondary">
              Rows per page:
            </Typography>
            <FormControl size="small">
              <Select
                value={rowsPerPage}
                onChange={handleRowsPerPageChange}
                sx={{ minWidth: 70 }}
                disabled={loading}
              >
                <MenuItem value={5}>5</MenuItem>
                <MenuItem value={10}>10</MenuItem>
                <MenuItem value={25}>25</MenuItem>
                <MenuItem value={50}>50</MenuItem>
              </Select>
            </FormControl>
          </Box>
          
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
            <Typography variant="body2" color="text.secondary">
              Page {currentPage} of {totalPages}
            </Typography>
            <Pagination
              count={totalPages}
              page={currentPage}
              onChange={handlePageChange}
              color="primary"
              size="small"
              disabled={loading}
              sx={{
                '& .MuiPaginationItem-root': {
                  color: '#06424D',
                  '&.Mui-selected': {
                    backgroundColor: '#06424D',
                    color: 'white',
                  },
                },
              }}
            />
          </Box>
        </Box>
      )}

      {/* Import Dialog */}
      <Dialog
        open={importDialogOpen}
        onClose={() => {
          setImportDialogOpen(false);
          resetImport();
        }}
        maxWidth="md"
        fullWidth
      >
        <DialogTitle>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <CloudUploadIcon sx={{ color: '#2196f3' }} />
            Import Courses from CSV
          </Box>
        </DialogTitle>
        <DialogContent>
          <Box sx={{ mt: 2 }}>
            {/* File Selection */}
            <Paper sx={{ p: 3, mb: 3, border: '2px dashed #2196f3', borderRadius: 2 }}>
              <Box sx={{ textAlign: 'center' }}>
                <CloudUploadIcon sx={{ fontSize: 48, color: '#2196f3', mb: 2 }} />
                <Typography variant="h6" gutterBottom>
                  Select CSV File
                </Typography>
                <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
                  Choose a CSV file to import courses. Maximum file size: 10MB
                </Typography>
                
                <input
                  ref={fileInputRef}
                  type="file"
                  accept=".csv"
                  onChange={handleFileSelect}
                  style={{ display: 'none' }}
                />
                
                <Button
                  variant="outlined"
                  onClick={() => fileInputRef.current?.click()}
                  sx={{ mb: 2 }}
                >
                  Choose File
                </Button>
                
                {importFile && (
                  <Box sx={{ mt: 2 }}>
                    <Alert severity="info" sx={{ mb: 2 }}>
                      Selected file: {importFile.name} ({(importFile.size / 1024).toFixed(1)} KB)
                    </Alert>
                  </Box>
                )}
              </Box>
            </Paper>

            {/* Progress Bar */}
            {importLoading && (
              <Box sx={{ mb: 3 }}>
                <Typography variant="body2" gutterBottom>
                  Processing file...
                </Typography>
                <LinearProgress 
                  variant="determinate" 
                  value={importProgress} 
                  sx={{ height: 8, borderRadius: 4 }}
                />
                <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
                  {importProgress}% complete
                </Typography>
              </Box>
            )}

            {/* Action Buttons */}
            <Box sx={{ display: 'flex', gap: 2, mb: 3 }}>
              <Button
                variant="outlined"
                onClick={handlePreviewImport}
                disabled={!importFile || importLoading}
                startIcon={<InfoIcon />}
                sx={{ flex: 1 }}
              >
                Preview Import
              </Button>
              <Button
                variant="contained"
                onClick={handleImportCourses}
                disabled={!importFile || importLoading}
                startIcon={<UploadIcon />}
                sx={{ flex: 1 }}
              >
                Import Courses
              </Button>
            </Box>

            {/* Preview Results */}
            {showPreview && previewResults && (
              <Card sx={{ mb: 3, border: '1px solid #2196f3' }}>
                <CardContent>
                  <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                    <InfoIcon sx={{ color: '#2196f3', mr: 1 }} />
                    <Typography variant="h6">Preview Results</Typography>
                  </Box>
                  
                  <Grid container spacing={2} sx={{ mb: 2 }}>
                    <Grid item xs={3}>
                      <Typography variant="body2" color="text.secondary">Total Rows</Typography>
                      <Typography variant="h6">{previewResults.totalRows}</Typography>
                    </Grid>
                    <Grid item xs={3}>
                      <Typography variant="body2" color="text.secondary">Valid</Typography>
                      <Typography variant="h6" sx={{ color: '#4caf50' }}>
                        {previewResults.validRows}
                      </Typography>
                    </Grid>
                    <Grid item xs={3}>
                      <Typography variant="body2" color="text.secondary">Invalid</Typography>
                      <Typography variant="h6" sx={{ color: '#f44336' }}>
                        {previewResults.invalidRows}
                      </Typography>
                    </Grid>
                    <Grid item xs={3}>
                      <Typography variant="body2" color="text.secondary">Success Rate</Typography>
                      <Typography variant="h6" sx={{ color: '#2196f3' }}>
                        {previewResults.validationRate}%
                      </Typography>
                    </Grid>
                  </Grid>

                  {previewResults.detectedDepartments && previewResults.detectedDepartments.length > 0 && (
                    <Box sx={{ mb: 2 }}>
                      <Typography variant="body2" sx={{ fontWeight: 'bold' }}>
                        Detected Departments:
                      </Typography>
                      <Typography variant="body2">
                        {previewResults.detectedDepartments.join(', ')}
                      </Typography>
                    </Box>
                  )}

                  {previewResults.errors && previewResults.errors.length > 0 && (
                    <Alert severity="error" sx={{ mt: 2 }}>
                      <Typography variant="body2" sx={{ fontWeight: 'bold' }}>
                        {previewResults.errors.length} validation error(s) found
                      </Typography>
                      <Typography variant="body2">
                        {previewResults.errors.slice(0, 3).join('; ')}
                        {previewResults.errors.length > 3 && '...'}
                      </Typography>
                    </Alert>
                  )}
                </CardContent>
              </Card>
            )}

            {/* Import Results */}
            {importResults && renderImportResults(importResults)}
          </Box>
        </DialogContent>
        <DialogActions>
          <Button 
            onClick={() => {
              setImportDialogOpen(false);
              resetImport();
            }}
            disabled={importLoading}
          >
            Close
          </Button>
          {importResults && importResults.successCount > 0 && (
            <Button
              variant="contained"
              onClick={() => {
                setImportDialogOpen(false);
                resetImport();
                loadCourses();
              }}
              startIcon={<CheckCircleIcon />}
            >
              Done
            </Button>
          )}
        </DialogActions>
      </Dialog>

      {/* Add Course Modal */}
      <AddCourseModal
        open={addCourseOpen}
        onClose={() => setAddCourseOpen(false)}
        onSubmit={handleAddCourse}
        departments={departments}
        areas={areas}
        skills={skills}
        levels={levels}
        loading={loading}
      />

      {/* Edit Course Modal */}
      <EditCourseModal
        open={editCourseOpen}
        onClose={() => {
          setEditCourseOpen(false);
          setEditingCourse(null);
        }}
        onSubmit={handleUpdateCourse}
        course={editingCourse}
        departments={departments}
        areas={areas}
        skills={skills}
        levels={levels}
        loading={loading}
      />

      {/* Delete Confirmation Dialog */}
      <Dialog
        open={deleteDialogOpen}
        onClose={() => setDeleteDialogOpen(false)}
        maxWidth="sm"
        fullWidth
      >
        <DialogTitle>Confirm Delete</DialogTitle>
        <DialogContent>
          <DialogContentText>
            Are you sure you want to delete the course "{deletingCourse?.name}"?
            This action cannot be undone.
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button 
            onClick={() => setDeleteDialogOpen(false)}
            disabled={loading}
          >
            Cancel
          </Button>
          <Button 
            onClick={confirmDeleteCourse}
            color="error"
            variant="contained"
            disabled={loading}
          >
            {loading ? <CircularProgress size={20} /> : 'Delete'}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Bulk Delete Confirmation Dialog */}
      <Dialog
        open={bulkDeleteDialogOpen}
        onClose={() => setBulkDeleteDialogOpen(false)}
        maxWidth="sm"
        fullWidth
      >
        <DialogTitle>Confirm Bulk Delete</DialogTitle>
        <DialogContent>
          <DialogContentText>
            Are you sure you want to delete {selectedCourses.size} selected course(s)?
            This action cannot be undone.
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button 
            onClick={() => setBulkDeleteDialogOpen(false)}
            disabled={loading}
          >
            Cancel
          </Button>
          <Button 
            onClick={confirmBulkDelete}
            color="error"
            variant="contained"
            disabled={loading}
          >
            {loading ? <CircularProgress size={20} /> : `Delete ${selectedCourses.size} Course(s)`}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Snackbar for success/error messages */}
      <Snackbar
        open={!!error}
        autoHideDuration={6000}
        onClose={() => setError(null)}
        anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
      >
        <Alert onClose={() => setError(null)} severity="error" sx={{ width: '100%' }}>
          {error}
        </Alert>
      </Snackbar>

      <Snackbar
        open={!!success}
        autoHideDuration={4000}
        onClose={() => setSuccess(null)}
        anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
      >
        <Alert onClose={() => setSuccess(null)} severity="success" sx={{ width: '100%' }}>
          {success}
        </Alert>
      </Snackbar>
    </Box>
  );
};

export default CoursesTab;