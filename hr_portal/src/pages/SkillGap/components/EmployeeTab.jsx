// components/EmployeeTab.js - Complete implementation with CSV export and search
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
  Grid,
  Card,
  CardContent,
  Avatar,
  Tooltip,
} from '@mui/material';
import {
  ExpandMore as ExpandMoreIcon,
  Search as SearchIcon,
  Clear as ClearIcon,
  Refresh as RefreshIcon,
  Download as DownloadIcon,
  GetApp as GetAppIcon,
  Person as PersonIcon,
  Email as EmailIcon,
  Business as BusinessIcon,
  Work as WorkIcon,
} from '@mui/icons-material';
import FilterSection from './FilterSection';
import api from '../../../services/api'; // Custom axios

const EmployeeTab = () => {
  // State management
  const [employees, setEmployees] = useState([]);
  const [selectedEmployees, setSelectedEmployees] = useState(new Set());
  const [filterExpanded, setFilterExpanded] = useState(false);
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
    employeeNumber: '',
    firstName: '',
    lastName: '',
    emailAddress: '',
    department: '',
    division: '',
    jobTitle: '',
    supervisorNumber: '',
  });

  // Metadata options
  const [departments, setDepartments] = useState([]);
  const [divisions, setDivisions] = useState([]);
  const [jobTitles, setJobTitles] = useState([]);
  const [loadingMetadata, setLoadingMetadata] = useState(true);

  // Export state
  const [exportLoading, setExportLoading] = useState(false);

  // Get initials for avatar
  const getInitials = (firstName, lastName) => {
    const first = firstName ? firstName.charAt(0).toUpperCase() : '';
    const last = lastName ? lastName.charAt(0).toUpperCase() : '';
    return `${first}${last}`;
  };

  // Dynamic color generation for departments
  const generateDynamicColor = (text) => {
    // Generate a hash from the text
    let hash = 0;
    for (let i = 0; i < text.length; i++) {
      const char = text.charCodeAt(i);
      hash = ((hash << 5) - hash) + char;
      hash = hash & hash; // Convert to 32bit integer
    }
    
    // Convert hash to positive number
    hash = Math.abs(hash);
    
    // Generate HSL color with good contrast
    const hue = hash % 360;
    const saturation = 45 + (hash % 30); // 45-75%
    const lightness = 35 + (hash % 20); // 35-55%
    
    return {
      background: `hsla(${hue}, ${saturation}%, ${lightness}%, 0.1)`,
      text: `hsl(${hue}, ${saturation}%, ${Math.max(lightness - 15, 20)}%)`
    };
  };

  // Get department color for chips with fallback to predefined colors
  const getDepartmentColor = (department) => {
    if (!department) return '#E0E0E0';
    
    // Predefined colors for common departments (optional for consistency)
    const predefinedColors = {
      'Engineering': '#007B401C',
      'Commercial Support Department': '#D47B121A',
      'Enterprise Business': '#DE061D1A',
      'Human Resources': '#9C27B01A',
      'Finance': '#FF57221A',
      'Information Technology': '#2196F31A',
      'Marketing': '#E91E631A',
      'Operations': '#FF98001A',
      'Sales': '#4CAF501A',
      'Legal': '#7951881A',
      'Security': '#F443361A',
      'Quality Assurance': '#00BCD41A',
    };
    
    // Use predefined color if available, otherwise generate dynamic color
    if (predefinedColors[department]) {
      return predefinedColors[department];
    }
    
    return generateDynamicColor(department).background;
  };

  const getDepartmentTextColor = (department) => {
    if (!department) return '#666666';
    
    // Predefined text colors for common departments
    const predefinedTextColors = {
      'Engineering': '#007B40',
      'Commercial Support Department': '#D47B12',
      'Enterprise Business': '#D61328',
      'Human Resources': '#9C27B0',
      'Finance': '#FF5722',
      'Information Technology': '#2196F3',
      'Marketing': '#E91E63',
      'Operations': '#FF9800',
      'Sales': '#4CAF50',
      'Legal': '#795188',
      'Security': '#F44336',
      'Quality Assurance': '#00BCD4',
    };
    
    // Use predefined text color if available, otherwise generate dynamic color
    if (predefinedTextColors[department]) {
      return predefinedTextColors[department];
    }
    
    return generateDynamicColor(department).text;
  };

  // Load metadata (departments, divisions, job titles)
  const loadMetadata = useCallback(async () => {
    try {
      setLoadingMetadata(true);
      
      // Extract unique values from all employees data
      const response = await api.post('/SkillGap/GetAllEmployee');
      
      if (response.data.success) {
        const allEmployees = response.data.data;
        
        // Extract unique departments
        const uniqueDepartments = [...new Set(allEmployees.map(emp => emp.department).filter(Boolean))];
        setDepartments(uniqueDepartments.map(dept => ({ value: dept, label: dept })));
        
        // Extract unique divisions
        const uniqueDivisions = [...new Set(allEmployees.map(emp => emp.division).filter(Boolean))];
        setDivisions(uniqueDivisions.map(div => ({ value: div, label: div })));
        
        // Extract unique job titles
        const uniqueJobTitles = [...new Set(allEmployees.map(emp => emp.job?.title).filter(Boolean))];
        setJobTitles(uniqueJobTitles.map(title => ({ value: title, label: title })));
      }
    } catch (error) {
      console.error('Error loading metadata:', error);
      setError('Failed to load filter options');
    } finally {
      setLoadingMetadata(false);
    }
  }, []);

  // Load employees with search and pagination
  const loadEmployees = useCallback(async (page = currentPage, pageSize = rowsPerPage, searchFilters = filters) => {
    try {
      setLoading(true);
      setError(null);

      const response = await api.post('/SkillGap/GetAllEmployee');
      
      if (response.data.success) {
        let filteredEmployees = response.data.data;

        // Apply filters
        if (searchFilters.employeeNumber) {
          filteredEmployees = filteredEmployees.filter(emp => 
            emp.employeeNumber.toLowerCase().includes(searchFilters.employeeNumber.toLowerCase())
          );
        }
        if (searchFilters.firstName) {
          filteredEmployees = filteredEmployees.filter(emp => 
            emp.firstName.toLowerCase().includes(searchFilters.firstName.toLowerCase())
          );
        }
        if (searchFilters.lastName) {
          filteredEmployees = filteredEmployees.filter(emp => 
            emp.lastName.toLowerCase().includes(searchFilters.lastName.toLowerCase())
          );
        }
        if (searchFilters.emailAddress) {
          filteredEmployees = filteredEmployees.filter(emp => 
            emp.emailAddress.toLowerCase().includes(searchFilters.emailAddress.toLowerCase())
          );
        }
        if (searchFilters.department) {
          filteredEmployees = filteredEmployees.filter(emp => emp.department === searchFilters.department);
        }
        if (searchFilters.division) {
          filteredEmployees = filteredEmployees.filter(emp => emp.division === searchFilters.division);
        }
        if (searchFilters.jobTitle) {
          filteredEmployees = filteredEmployees.filter(emp => emp.job?.title === searchFilters.jobTitle);
        }
        if (searchFilters.supervisorNumber) {
          filteredEmployees = filteredEmployees.filter(emp => 
            emp.supervisorNumber?.toLowerCase().includes(searchFilters.supervisorNumber.toLowerCase())
          );
        }

        // Calculate pagination
        const total = filteredEmployees.length;
        const pages = Math.ceil(total / pageSize);
        const startIndex = (page - 1) * pageSize;
        const endIndex = startIndex + pageSize;
        const paginatedEmployees = filteredEmployees.slice(startIndex, endIndex);

        setEmployees(paginatedEmployees);
        setTotalCount(total);
        setTotalPages(pages);
      } else {
        setError(response.data.message || 'Failed to load employees');
      }
    } catch (error) {
      console.error('Error loading employees:', error);
      setError('Failed to load employees. Please try again.');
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
      loadEmployees();
    }
  }, [loadEmployees, loadingMetadata]);

  // Handle employee selection
  const handleSelectEmployee = (employeeId) => {
    setSelectedEmployees(prev => {
      const newSelected = new Set(prev);
      if (newSelected.has(employeeId)) {
        newSelected.delete(employeeId);
      } else {
        newSelected.add(employeeId);
      }
      return newSelected;
    });
  };

  const handleSelectAll = (event) => {
    if (event.target.checked) {
      setSelectedEmployees(new Set(employees.map(employee => employee.id)));
    } else {
      setSelectedEmployees(new Set());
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
      employeeNumber: '',
      firstName: '',
      lastName: '',
      emailAddress: '',
      department: '',
      division: '',
      jobTitle: '',
      supervisorNumber: '',
    });
    setCurrentPage(1);
  };

  const handleSearch = () => {
    setCurrentPage(1);
    setSelectedEmployees(new Set());
    loadEmployees(1, rowsPerPage, filters);
  };

  // Handle pagination
  const handlePageChange = (event, value) => {
    setCurrentPage(value);
    setSelectedEmployees(new Set());
    loadEmployees(value, rowsPerPage, filters);
  };

  const handleRowsPerPageChange = (event) => {
    const newRowsPerPage = event.target.value;
    setRowsPerPage(newRowsPerPage);
    setCurrentPage(1);
    setSelectedEmployees(new Set());
    loadEmployees(1, newRowsPerPage, filters);
  };

  const clearSelection = () => {
    setSelectedEmployees(new Set());
  };

  const handleRefresh = () => {
    setSelectedEmployees(new Set());
    setCurrentPage(1);
    setFilters({
      employeeNumber: '',
      firstName: '',
      lastName: '',
      emailAddress: '',
      department: '',
      division: '',
      jobTitle: '',
      supervisorNumber: '',
    });
    loadEmployees();
    loadMetadata();
  };

  // Export functionality
  const handleExportEmployees = async () => {
    try {
      setExportLoading(true);
      
      // Get all employees for export (not just current page)
      const response = await api.post('/SkillGap/GetAllEmployee');
      
      if (response.data.success) {
        let exportData = response.data.data;

        // Apply current filters to export data
        if (filters.employeeNumber) {
          exportData = exportData.filter(emp => 
            emp.employeeNumber.toLowerCase().includes(filters.employeeNumber.toLowerCase())
          );
        }
        if (filters.firstName) {
          exportData = exportData.filter(emp => 
            emp.firstName.toLowerCase().includes(filters.firstName.toLowerCase())
          );
        }
        if (filters.lastName) {
          exportData = exportData.filter(emp => 
            emp.lastName.toLowerCase().includes(filters.lastName.toLowerCase())
          );
        }
        if (filters.emailAddress) {
          exportData = exportData.filter(emp => 
            emp.emailAddress.toLowerCase().includes(filters.emailAddress.toLowerCase())
          );
        }
        if (filters.department) {
          exportData = exportData.filter(emp => emp.department === filters.department);
        }
        if (filters.division) {
          exportData = exportData.filter(emp => emp.division === filters.division);
        }
        if (filters.jobTitle) {
          exportData = exportData.filter(emp => emp.job?.title === filters.jobTitle);
        }
        if (filters.supervisorNumber) {
          exportData = exportData.filter(emp => 
            emp.supervisorNumber?.toLowerCase().includes(filters.supervisorNumber.toLowerCase())
          );
        }

        // Convert to CSV
        const csvContent = convertToCSV(exportData);
        downloadCSV(csvContent, 'employees_export.csv');
        
        setSuccess(`Successfully exported ${exportData.length} employees`);
      } else {
        setError('Failed to export employees');
      }
    } catch (error) {
      console.error('Error exporting employees:', error);
      setError('Failed to export employees. Please try again.');
    } finally {
      setExportLoading(false);
    }
  };

  const convertToCSV = (data) => {
    const headers = [
      'Employee Number',
      'First Name',
      'Last Name',
      'Full Name',
      'Email Address',
      'Department',
      'Division',
      'Job Title',
      'Supervisor Number'
    ];

    const csvRows = [];
    csvRows.push(headers.join(','));

    data.forEach(employee => {
      const row = [
        `"${employee.employeeNumber || ''}"`,
        `"${employee.firstName || ''}"`,
        `"${employee.lastName || ''}"`,
        `"${employee.fullName || ''}"`,
        `"${employee.emailAddress || ''}"`,
        `"${employee.department || ''}"`,
        `"${employee.division || ''}"`,
        `"${employee.job?.title || ''}"`,
        `"${employee.supervisorNumber || ''}"`
      ];
      csvRows.push(row.join(','));
    });

    return csvRows.join('\n');
  };

  const downloadCSV = (csvContent, filename) => {
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    link.setAttribute('href', url);
    link.setAttribute('download', filename);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  };

  // Filter configuration
  const filterConfig = [
    // First row filters
    {
      name: 'employeeNumber',
      label: 'Employee Number',
      value: filters.employeeNumber,
      onChange: handleFilterChange('employeeNumber'),
      placeholder: 'Enter Employee Number',
      type: 'text',
    },
    {
      name: 'firstName',
      label: 'First Name',
      value: filters.firstName,
      onChange: handleFilterChange('firstName'),
      placeholder: 'Enter First Name',
      type: 'text',
    },
    {
      name: 'lastName',
      label: 'Last Name',
      value: filters.lastName,
      onChange: handleFilterChange('lastName'),
      placeholder: 'Enter Last Name',
      type: 'text',
    },
    // Second row filters
    {
      name: 'department',
      label: 'Department',
      value: filters.department,
      onChange: handleFilterChange('department'),
      options: departments,
      placeholder: 'Select Department',
      type: 'select',
    },
    {
      name: 'division',
      label: 'Division',
      value: filters.division,
      onChange: handleFilterChange('division'),
      options: divisions,
      placeholder: 'Select Division',
      type: 'select',
    },
    {
      name: 'jobTitle',
      label: 'Job Title',
      value: filters.jobTitle,
      onChange: handleFilterChange('jobTitle'),
      options: jobTitles,
      placeholder: 'Select Job Title',
      type: 'select',
    },
  ];

  const isAllSelected = selectedEmployees.size === employees.length && employees.length > 0;
  const isIndeterminate = selectedEmployees.size > 0 && selectedEmployees.size < employees.length;

  return (
    <Box>
      {/* Header with Export and Refresh buttons */}
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h5" sx={{ fontWeight: 'bold', color: '#06424D' }}>
          Employees
        </Typography>
        <Box sx={{ display: 'flex', gap: 2 }}>
          {/* Export Employees Button */}
          <Button
            variant="outlined"
            onClick={handleExportEmployees}
            startIcon={exportLoading ? <CircularProgress size={16} /> : <GetAppIcon />}
            disabled={exportLoading || loading}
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
            {exportLoading ? 'Exporting...' : 'Export Employees'}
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
          disabled={selectedEmployees.size === 0}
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
            Showing {((currentPage - 1) * rowsPerPage) + 1}-{Math.min(currentPage * rowsPerPage, totalCount)} of {totalCount} employees
            {selectedEmployees.size > 0 && ` (${selectedEmployees.size} selected)`}
          </>
        )}
      </Typography>

      {/* Loading indicator */}
      {loading && (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 3 }}>
          <CircularProgress />
        </Box>
      )}

      {/* Employees Table */}
      <TableContainer component={Paper} sx={{ border: '1px solid #e0e0e0', borderRadius: '8px' }}>
        <Table>
          <TableHead sx={{ backgroundColor: '#f8f9fa'}}>
            <TableRow>
              <TableCell padding="checkbox">
                <Checkbox
                  indeterminate={isIndeterminate}
                  checked={isAllSelected}
                  onChange={handleSelectAll}
                  disabled={loading || employees.length === 0}
                  sx={{ color: '#10706E', '&.Mui-checked': { color: '#10706E' } }}
                />
              </TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Employee</TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Employee Number</TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Email</TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Department</TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Division</TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Job Title</TableCell>
              <TableCell sx={{ fontWeight: '800', color: '#1A1C21', fontSize: "17px" }}>Supervisor</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {!loading && employees.length === 0 ? (
              <TableRow>
                <TableCell colSpan={8} sx={{ textAlign: 'center', py: 4 }}>
                  <Typography color="text.secondary">
                    No employees found matching your criteria
                  </Typography>
                </TableCell>
              </TableRow>
            ) : (
              employees.map((employee) => (
                <TableRow 
                  key={employee.id}
                  sx={{ 
                    '&:hover': { backgroundColor: '#f8f9fa' },
                    backgroundColor: selectedEmployees.has(employee.id) ? 'rgba(6, 66, 77, 0.05)' : 'transparent'
                  }}
                >
                  <TableCell padding="checkbox">
                    <Checkbox
                      checked={selectedEmployees.has(employee.id)}
                      onChange={() => handleSelectEmployee(employee.id)}
                      sx={{ color: '#06424D', '&.Mui-checked': { color: '#06424D' } }}
                    />
                  </TableCell>
                  <TableCell>
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                      <Avatar
                        sx={{
                          bgcolor: '#10706E',
                          width: 36,
                          height: 36,
                          fontSize: '14px',
                          fontWeight: 'bold'
                        }}
                      >
                        {getInitials(employee.firstName, employee.lastName)}
                      </Avatar>
                      <Box>
                        <Typography variant="body2" sx={{ fontWeight: 500, fontSize: "16px" }}>
                          {employee.fullName}
                        </Typography>
                        <Typography variant="caption" color="text.secondary">
                          {employee.firstName} {employee.lastName}
                        </Typography>
                      </Box>
                    </Box>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2" sx={{ fontWeight: 400, fontSize: "16px" }}>
                      {employee.employeeNumber}
                    </Typography>
                  </TableCell>
                  <TableCell sx={{ maxWidth: 200 }}>
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <EmailIcon sx={{ color: '#666', fontSize: 16 }} />
                      <Typography 
                        variant="body2" 
                        sx={{ 
                          fontWeight: 400,
                          fontSize: "16px",
                          overflow: 'hidden',
                          textOverflow: 'ellipsis',
                          whiteSpace: 'nowrap'
                        }}
                      >
                        {employee.emailAddress}
                      </Typography>
                    </Box>
                  </TableCell>
                  <TableCell>
                    <Chip
                      label={employee.department}
                      size="small"
                      sx={{
                        backgroundColor: getDepartmentColor(employee.department),
                        color: getDepartmentTextColor(employee.department),
                        fontWeight: 'bold',
                        fontSize: '13px',
                        maxWidth: 150,
                      }}
                    />
                  </TableCell>
                  <TableCell sx={{ maxWidth: 150 }}>
                    <Typography 
                      variant="body2" 
                      sx={{ 
                        fontWeight: 400,
                        fontSize: "16px",
                        overflow: 'hidden',
                        textOverflow: 'ellipsis',
                        whiteSpace: 'nowrap'
                      }}
                    >
                      {employee.division}
                    </Typography>
                  </TableCell>
                  <TableCell sx={{ maxWidth: 150 }}>
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <WorkIcon sx={{ color: '#666', fontSize: 16 }} />
                      <Typography 
                        variant="body2" 
                        sx={{ 
                          fontWeight: 400,
                          fontSize: "16px",
                          overflow: 'hidden',
                          textOverflow: 'ellipsis',
                          whiteSpace: 'nowrap'
                        }}
                      >
                        {employee.job?.title || 'N/A'}
                      </Typography>
                    </Box>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2" sx={{ fontWeight: 400, fontSize: "16px" }}>
                      {employee.supervisorNumber || 'N/A'}
                    </Typography>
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

export default EmployeeTab;