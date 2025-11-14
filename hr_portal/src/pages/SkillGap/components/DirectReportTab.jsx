// components/DirectReportTab.js
import React, { useState, useEffect } from 'react';
import {
  Box,
  Typography,
  Grid,
  Card,
  CardContent,
  Button,
  LinearProgress,
  Alert,
  CircularProgress,
} from '@mui/material';
import CustomSelect from '../../../components/CustomSelect';
import { CheckCircle } from '@mui/icons-material';
import api from '../../../services/api';

const DirectReportTab = ({ apiData }) => {
  const [selectedEmployee, setSelectedEmployee] = useState('');
  const [employeeCoursesData, setEmployeeCoursesData] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  // Set default selected employee when apiData loads
  useEffect(() => {
    if (apiData) {
      // Set main employee as default if available, otherwise first from employeesList
      if (apiData.employee?.employeeNumber) {
        setSelectedEmployee(apiData.employee.employeeNumber);
      } else if (apiData.employeesList && apiData.employeesList.length > 0) {
        setSelectedEmployee(apiData.employeesList[0].employeeNumber);
      }
    }
  }, [apiData]);

  // Load employee courses when selectedEmployee changes
  useEffect(() => {
    if (selectedEmployee) {
      loadEmployeeCoursesData(selectedEmployee);
    }
  }, [selectedEmployee]);

  // Function to load employee courses data from API
  const loadEmployeeCoursesData = async (employeeNumber) => {
    setLoading(true);
    setError(null);
    
    try {
      console.log('Loading courses for employee:', employeeNumber);
      
      // Call the same API endpoint used in SkillGapPage
      const result = await api.get(`/SkillGap/view-data/${employeeNumber}`);
      
      console.log('Employee courses API Response:', result);
      
      // Handle different possible response structures
      let responseData = result;
      
      // If the api service wraps the response in a data property
      if (result?.data && typeof result.data === 'object') {
        responseData = result.data;
      }
      
      // Check if we have the expected structure
      if (responseData?.success && responseData.data) {
        setEmployeeCoursesData(responseData.data);
        console.log('Employee courses data loaded successfully:', responseData.data);
      } else if (responseData?.employee) {
        // Direct data structure without success wrapper
        setEmployeeCoursesData(responseData);
        console.log('Employee courses data loaded (direct structure):', responseData);
      } else {
        console.error('Unexpected API response structure:', responseData);
        throw new Error(responseData?.message || 'Invalid response structure');
      }
    } catch (err) {
      console.error('Error loading employee courses data:', err);
      console.error('Error details:', {
        message: err.message,
        response: err.response,
        stack: err.stack
      });
      setError(err.message || err.toString() || 'Failed to load employee courses data');
    } finally {
      setLoading(false);
    }
  };

  // Get available employees for dropdown (main employee + direct reports)
  const getEmployeeOptions = () => {
    if (!apiData) return [];
    
    const options = [];
    
    // Add main employee
    if (apiData.employee?.employeeNumber) {
      options.push({
        value: apiData.employee.employeeNumber,
        label: `${apiData.employee.fullName || 'Unknown'} (${apiData.employee.job?.title || 'Manager'})`
      });
    }
    
    // Add employees list (direct reports)
    if (apiData.employeesList && Array.isArray(apiData.employeesList) && apiData.employeesList.length > 0) {
      apiData.employeesList.forEach(emp => {
        if (emp?.employeeNumber) {
          options.push({
            value: emp.employeeNumber,
            label: `${emp.fullName || 'Unknown'} (${emp.job?.title || 'Employee'})`
          });
        }
      });
    }
    
    return options;
  };

  // Get selected employee details from main apiData
  const getSelectedEmployeeData = () => {
    if (!apiData || !selectedEmployee) return null;
    
    // Check if selected employee is the main employee
    if (apiData.employee?.employeeNumber === selectedEmployee) {
      return apiData.employee;
    }
    
    // Check if selected employee is in employeesList
    if (apiData.employeesList && Array.isArray(apiData.employeesList)) {
      return apiData.employeesList.find(emp => emp?.employeeNumber === selectedEmployee);
    }
    
    return null;
  };

  // Get assigned courses for selected employee from employeeCoursesData
  const getEmployeeAssignedCourses = () => {
    if (!employeeCoursesData?.employeeCourses || !employeeCoursesData?.coursesList) return [];
    
    // Get employee courses for selected employee
    const employeeCourses = employeeCoursesData.employeeCourses.filter(ec => ec?.employeePF === selectedEmployee);
    
    // Match with course details from coursesList
    const assignedCourses = employeeCourses.map(ec => {
      const courseDetails = employeeCoursesData.coursesList?.find(course => course?.id === ec?.courseID);
      if (!courseDetails) return null;
      
      return {
        ...courseDetails,
        assignedDate: ec.assignedDate,
        isCompleted: ec.isCompleted || false,
        completedDate: ec.completedDate,
        status: ec.status,
      };
    }).filter(course => course?.id); // Filter out courses not found in coursesList
    
    return assignedCourses;
  };

  // Calculate progress for selected employee
  const calculateEmployeeProgress = () => {
    const assignedCourses = getEmployeeAssignedCourses();
    if (assignedCourses.length === 0) return { completed: 0, total: 0, percentage: 0 };
    
    const completed = assignedCourses.filter(course => course?.isCompleted).length;
    const total = assignedCourses.length;
    const percentage = total > 0 ? Math.round((completed / total) * 100) : 0;
    
    return { completed, total, percentage };
  };

  // Handle employee selection change
  const handleEmployeeChange = (event) => {
    const newEmployeeNumber = event.target?.value;
    if (newEmployeeNumber) {
      setSelectedEmployee(newEmployeeNumber);
      console.log('Selected employee changed to:', newEmployeeNumber);
    }
  };

  // Course Card Component (matching SkillGapPage design)
  const CourseCard = ({ course, index }) => {
    // Safety check for course object
    if (!course) return null;
    
    // Generate mock data for course details not in API
    const mockLevels = ['Beginner', 'Intermediate', 'Advanced'];
    const level = mockLevels[index % 3];
    
    return (
      <Grid item xs={12} sm={6} md={4} lg={3}>
        <Card
          sx={{
            width: '304px',
            height: '324px',
            display: 'flex',
            flexDirection: 'column',
            justifyContent: 'space-between',
            boxShadow: 'none',
            borderRadius: '6px',
            overflow: 'hidden',
            paddingBottom: '15px',
            gap: '18px',
            border: course.isCompleted ? '2px solid #4CAF50' : '1px solid #0E7074',
            backgroundColor: course.isCompleted ? '#f0f8f0' : '#f8fff8',
            transition: 'all 0.3s ease',
            '&:hover': {
              boxShadow: '0 4px 12px rgba(0,0,0,0.1)',
              transform: 'translateY(-2px)',
            }
          }}
        >
          {/* Title Header */}
          <Box sx={{ backgroundColor: '#F6F6F6', px: 2, py: 1.5 }}>
            <Typography
              sx={{
                fontFamily: 'Zain',
                fontWeight: 800,
                fontSize: '20px',
                lineHeight: '24px',
                color: '#06424D',
                width: '264px',
                height: '49px',
                display: '-webkit-box',
                WebkitLineClamp: 2,
                WebkitBoxOrient: 'vertical',
                overflow: 'hidden',
              }}
            >
              {course.name || 'Untitled Course'}
            </Typography>
          </Box>

          {/* Content */}
          <CardContent sx={{ flexGrow: 1, display: 'flex', flexDirection: 'column', px: 2, pt: 2, pb: 0 }}>
            {/* Level */}
            <Box sx={{ mb: 1.5, display: 'flex', alignItems: 'center', gap: 1 }}>
              <Typography variant="body2" color="text.primary">
                Level
              </Typography>
              <Box
                display="flex"
                alignItems="center"
                gap={1.5}
                px={1.5}
                py={1}
                borderRadius="5px"
                bgcolor="white"
                border={
                  level === 'Beginner'
                    ? '1px solid #abdaae'
                    : level === 'Intermediate'
                    ? '1px solid #ECD0A2'
                    : '1px solid #FBA5A8'
                }
              >
                <Typography
                  fontSize={13}
                  fontFamily="Zain"
                  color={
                    level === 'Beginner'
                      ? '#03930b'
                      : level === 'Intermediate'
                      ? '#ED960A'
                      : '#E2060F'
                  }
                >
                  {level}
                </Typography>

                <Box display="flex" alignItems="flex-end" gap="2.53px">
                  {Array.from({ length: 3 }).map((_, i) => {
                    let activeColor = '#efefef'; // default gray

                    if (level === 'Beginner' && i === 0) activeColor = '#03930b';
                    if (level === 'Intermediate' && i < 2) activeColor = '#ED960A';
                    if (level === 'Advanced') activeColor = '#E2060F';

                    return (
                      <Box
                        key={i}
                        width="3.81px"
                        height={`${7.62 + i * 3.81}px`}
                        bgcolor={activeColor}
                        borderRadius="0.76px"
                      />
                    );
                  })}
                </Box>
              </Box>
            </Box>

            {/* Details */}
            <Box sx={{ mb: 2 }}>
              <Typography variant="body2" color="text.secondary" sx={{ mb: 0.5 }}>
                <strong>Offered by:</strong> {course.provider || 'N/A'}
              </Typography>
              <Typography variant="body2" color="text.secondary" sx={{ mb: 0.5 }}>
                <strong>Website:</strong>{' '}
                {course.website ? (
                  <a
                    href={course.website}
                    target="_blank"
                    rel="noopener noreferrer"
                    style={{ color: '#06424D', textDecoration: 'underline' }}
                  >
                    View Course
                  </a>
                ) : 'N/A'}
              </Typography>
              <Typography variant="body2" color="text.secondary" sx={{ mb: 0.5 }}>
                <strong>Time to complete:</strong> {course.duration || 'N/A'}
              </Typography>
              <Typography variant="body2" color="text.secondary" sx={{ mb: 0.5 }}>
                <strong>Assigned Date:</strong> {course.assignedDate ? new Date(course.assignedDate).toLocaleDateString() : 'N/A'}
              </Typography>
              {course.isCompleted && course.completedDate && (
                <Typography variant="body2" color="success.main" sx={{ mb: 0.5 }}>
                  <strong>Completed:</strong> {new Date(course.completedDate).toLocaleDateString()}
                </Typography>
              )}
            </Box>

            {/* Actions */}
            <Box sx={{ display: 'flex', justifyContent: 'space-between' }}>
              <Button
                variant="text"
                sx={{
                  height: '36px',
                  padding: '9px 16px',
                  borderRadius: '5px',
                  backgroundColor: '#F9F9F9',
                  color: '#000',
                  textTransform: 'none',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  gap: '8px',
                  '&:hover': {
                    backgroundColor: 'transparent',
                    textDecoration: 'underline',
                  },
                }}
                endIcon="→"
              >
                Course Details
              </Button>

              <Button
                variant="contained"
                size="small"
                disabled={true}
                sx={{
                  width: '127px',
                  height: '36px',
                  padding: '9px 16px',
                  border: 'none',
                  borderRadius: '5px',
                  textTransform: 'none',
                  fontSize: '0.8rem',
                  backgroundColor: course.isCompleted ? '#4CAF50' : '#0E7074',
                  color: 'white',
                  boxShadow: 'none',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  gap: '8px',
                  '&:disabled': {
                    backgroundColor: course.isCompleted ? '#4CAF50' : '#0E7074',
                    color: 'white',
                    opacity: 1,
                  }
                }}
                endIcon={<CheckCircle />}
              >
                {course.isCompleted ? 'Completed' : 'Assigned'}
              </Button>
            </Box>
          </CardContent>
        </Card>
      </Grid>
    );
  };

  // Show loading or error states
  if (!apiData) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '300px' }}>
        <CircularProgress />
        <Typography sx={{ ml: 2 }}>Loading employee data...</Typography>
      </Box>
    );
  }

  if (!apiData.employeesList || !Array.isArray(apiData.employeesList) || apiData.employeesList.length === 0) {
    return (
      <Alert severity="info">
        No direct reports found for this manager.
      </Alert>
    );
  }

  const selectedEmployeeData = getSelectedEmployeeData();
  const assignedCourses = getEmployeeAssignedCourses();
  const progress = calculateEmployeeProgress();

  // Safety check for selectedEmployeeData
  if (!selectedEmployeeData) {
    return (
      <Alert severity="warning">
        Selected employee data not found. Please select a valid employee.
      </Alert>
    );
  }

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography 
          variant="h4" 
          sx={{ 
            fontWeight: 'bold',
            color: '#06424D',
            fontSize: '1.75rem'
          }}
        >
          Direct Report
        </Typography>
        <Typography
          sx={{
            fontFamily: 'inherit',
            fontWeight: 400,
            fontSize: '15px',
            color: '#000000',
          }}
        >
          Completed profiles: {employeeCoursesData?.progress || apiData?.progress || '0/0'}
        </Typography>
      </Box>

      {/* Employee Selection */}
      <Box
        sx={{
          display: 'flex',
          padding: '17px 30px 25px 30px',
          alignItems: 'center',
          gap: '100px',
          alignSelf: 'stretch',
          borderRadius: '7px',
          border: '1px solid #EFECEC',
          backgroundColor: '#FFF',
          mb: 4,
        }}
      >        
        <CustomSelect
          label="Select Employee"
          value={selectedEmployee}
          onChange={handleEmployeeChange}
          options={getEmployeeOptions()}
          placeholder="Select an employee"
          fullWidth={false}
          labelStyle={{color:"black",fontSize:"20px"}}
        />
        <Box sx={{ marginLeft:"auto"}}>
          <Typography variant="h5" sx={{ color: '#252525', fontWeight: 'bold', mb: 1 }}>
            {selectedEmployeeData.fullName || 'Unknown Employee'}
          </Typography>
          <Typography
            variant="body1"
            sx={{
              color: '#252525', // var(--Black)
              textAlign: 'right',
              fontFamily: 'Zain',
              fontSize: '14px',
              fontStyle: 'normal',
              fontWeight: 400,
              lineHeight: 'normal',
            }}
          >
            {selectedEmployeeData.job?.title || 'Employee'} | PF: {selectedEmployeeData.employeeNumber || 'N/A'}
          </Typography>
        </Box>
      </Box>

      {/* Employee Info and Progress */}
      <Box sx={{ display: 'flex', gap: 3, mb: 4 }}>
        {/* Completed Profiles Card */}
        <Box
          sx={{
            display: 'flex',
            padding: '15px 22px 15px 26px',
            justifyContent: 'space-between',
            alignItems: 'center',
            minWidth: '800px',
            borderRadius: '8px',
            border: '1px solid #EFECEC',
            backgroundColor: '#FFF',
          }}
        >
          <Typography 
            variant="h6" 
            sx={{ 
              color: '#06424D', 
              fontWeight: 'bold',
              fontSize: '16px',
              fontFamily: 'inherit'
            }}
          >
            Completed profiles

                <Typography 
              variant="h3" 
              sx={{ 
                color: '#06424D', 
                fontWeight: 'bold',
                fontSize: '32px',
                fontFamily: 'inherit'
              }}
            >
 {employeeCoursesData?.progress || apiData?.progress || '0/0'}            </Typography>
          </Typography>
          
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
        
            <CheckCircle sx={{ color: '#06424D', fontSize: 32 }} />
          </Box>
        </Box>
        
        {/* Overall Progress Card */}
        {/* <Box 
          sx={{ 
            flex: 1,
            display: 'flex',
            flexDirection: 'column',
            padding: '15px 22px',
            borderRadius: '8px',
            border: '1px solid #EFECEC',
            backgroundColor: '#FFF',
          }}
        >
          <Typography 
            variant="h6" 
            sx={{ 
              color: '#06424D', 
              fontWeight: 'bold', 
              mb: 2,
              fontSize: '16px',
              fontFamily: 'inherit'
            }}
          >
            Over All Progress
          </Typography>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
            <Typography 
              variant="h4" 
              sx={{ 
                color: '#06424D', 
                fontWeight: 'bold', 
                minWidth: 80,
                fontSize: '32px',
                fontFamily: 'inherit'
              }}
            >
              {progress.percentage}%
            </Typography>
            <LinearProgress
              variant="determinate"
              value={progress.percentage}
              sx={{
                height: 12,
                borderRadius: 6,
                flex: 1,
                backgroundColor: '#e0e0e0',
                '& .MuiLinearProgress-bar': {
                  backgroundColor: '#4CAF50',
                  borderRadius: 6,
                },
              }}
            />
          </Box>
          <Typography 
            variant="body2" 
            sx={{ 
              color: '#666', 
              mt: 1,
              fontSize: '14px',
              fontFamily: 'inherit'
            }}
          >
            {progress.completed} of {progress.total} courses completed
          </Typography>
        </Box> */}
      </Box>

      {/* Loading state for employee courses */}
      {loading && (
        <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '200px' }}>
          <CircularProgress />
          <Typography sx={{ ml: 2 }}>Loading employee courses...</Typography>
        </Box>
      )}

      {/* Error state for employee courses */}
      {error && (
        <Alert severity="error" sx={{ mb: 3 }}>
          <Typography variant="h6" gutterBottom>
            Error Loading Employee Courses
          </Typography>
          <Typography variant="body2">
            {error}
          </Typography>
          <Button 
            variant="outlined" 
            sx={{ mt: 2 }}
            onClick={() => loadEmployeeCoursesData(selectedEmployee)}
          >
            Retry
          </Button>
        </Alert>
      )}

      {/* Assigned Courses Section */}
      {!loading && !error && (
        <Box sx={{ mb: 4 }}>
        
    

          {assignedCourses.length > 0 ? (
            <Grid container spacing={3}>
              {assignedCourses.map((course, index) => (
                <CourseCard key={course?.id || index} course={course} index={index} />
              ))}
            </Grid>
          ) : (
            <Alert severity="info">
              No courses have been assigned to {selectedEmployeeData.fullName || 'this employee'} yet.
            </Alert>
          )}
        </Box>
      )}

      {/* Debug Info */}
      {/* {employeeCoursesData && (
        <Box sx={{ mt: 4, p: 2, backgroundColor: '#f0f0f0', borderRadius: 1 }}>
          <Typography variant="subtitle2" gutterBottom>Debug Info:</Typography>
          <Typography variant="caption" component="div">
            Selected Employee: {selectedEmployee}
          </Typography>
          <Typography variant="caption" component="div">
            Employee Courses Found: {employeeCoursesData.employeeCourses?.length || 0}
          </Typography>
          <Typography variant="caption" component="div">
            Available Courses: {employeeCoursesData.coursesList?.length || 0}
          </Typography>
          <Typography variant="caption" component="div">
            Assigned Courses: {assignedCourses.length}
          </Typography>
          <Typography variant="caption" component="div">
            Progress: {employeeCoursesData.progress}
          </Typography>
        </Box>
      )} */}
    </Box>
  );
};

export default DirectReportTab;