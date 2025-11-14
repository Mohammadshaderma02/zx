import React, { useState, useEffect } from 'react';
import {
  Box,
  Container,
  Typography,
  Grid,
  Card,
  CardContent,
  Chip,
  Tabs,
  Tab,
  CircularProgress,
  Alert,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  IconButton,
} from '@mui/material';
import { default as Button } from '../../components/CustomButton';
import { useLocation } from 'react-router-dom';
import Header from '../../components/Header';
import CustomSelect from '../../components/CustomSelect';
import DirectReportTab from './components/DirectReportTab';
import EmployeeTab from './components/EmployeeTab'
import CoursesTab from './components/CoursesTab';
import FeedbackModal from './components/FeedbackModal';
import CheckCircleIcon from '@mui/icons-material/CheckCircle';
import BarChartTwoToneIcon from '@mui/icons-material/BarChartTwoTone';
import CloseIcon from '@mui/icons-material/Close';
import {
  EmojiPeople,
  ViewQuilt as EmployeeCoursesIcon,
  MenuBook as CoursesIcon,
  Feedback as FeedbackIcon,
} from '@mui/icons-material';

import { useAuth } from '../../contexts/AuthContext';
import api from '../../services/api';
import CustomLabel from '../../components/CustomLabel';
import ReportsPage from './components/ReportsPage';

const SkillGapPage = () => {
  const location = useLocation();
  const { user, hasPermission } = useAuth();
  
  // State for API data
  const [apiData, setApiData] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [refersh, setRefersh] = useState(0);
  
  // State for form selections
  const [selectedEmployee, setSelectedEmployee] = useState('');
  const [selectedSkill, setSelectedSkill] = useState(''); // Default to Power BI
  
  // State for UI
  const [activeTab, setActiveTab] = useState(0);
  const [feedbackModalOpen, setFeedbackModalOpen] = useState(false);
  const [assigningCourse, setAssigningCourse] = useState(null); // Track which course is being assigned
  const [assignedCourses, setAssignedCourses] = useState(new Set()); // Track newly assigned courses
  const [submitError, setSubmitError] = useState(null);
  const [submitSuccess, setSubmitSuccess] = useState(false);
  const [successPopupOpen, setSuccessPopupOpen] = useState(false);
  const [assignedCourseName, setAssignedCourseName] = useState('');

  // Get header title from navigation state
  const headerTitle = 'Skill Gap';

  // Helper function to get tab configuration based on user role and permissions
  const getTabConfig = () => {
    const baseTabs = [
      {
        icon: <EmployeeCoursesIcon />,
        label: user?.isDirector ? "All Report" : "Employee Courses",
        value: 0
      }
    ];

    let tabIndex = 1; // Start from 1 for subsequent tabs

    // Only add Direct Report tab if user is NOT a director
    if (!user?.isDirector) {
      baseTabs.push({
        icon: <BarChartTwoToneIcon />,
        label: "Direct Report",
        value: tabIndex
      });
      tabIndex++;
    }

    // Add Courses tab only if user has permission (6,10)
    if (hasPermission(6, 10)) {
      baseTabs.push({
        icon: <CoursesIcon />,
        label: "Courses",
        value: tabIndex
      });
      tabIndex++;
    }
    if (hasPermission(6, 11)) {
      baseTabs.push({
        icon: <EmojiPeople  />,
        label: "EmployeesTab",
        value: tabIndex
      });
      tabIndex++;
    }

    // Add Feedback tab (always visible)
    baseTabs.push({
      icon: <FeedbackIcon />,
      label: "Feedback",
      value: tabIndex
    });

    return baseTabs;
  };

  // Load initial data when component mounts
  useEffect(() => {
    
    // Load with current user's employee number by default
    if (user?.employeeNT) {
      // Extract employee number from NT (assuming format like "DOMAIN\J001241")
      const employeeNumber = user.employeePF 
      loadSkillGapData(employeeNumber);

      // isCourseAssigned(0)
    } else {
      // Fallback to hardcoded value for testing
      loadSkillGapData(user.employeePF);
    }
  }, [user, refersh]);

  // Function to load skill gap data from API
  const loadSkillGapData = async (employeeNumber) => {
    setLoading(true);
    setError(null);

    try {
      // Using api.get instead of fetch
      const result = await api.get(`/SkillGap/view-data/${employeeNumber}`);
      
      console.log('Raw API Response:', result);
      
      // Handle different possible response structures
      let responseData = result;
      
      // If the api service wraps the response in a data property
      if (result.data && typeof result.data === 'object') {
        responseData = result.data;
      }
      
      // Check if we have the expected structure
      if (responseData && responseData.success && responseData.data) {
        setApiData(responseData.data);
        
        // Set default selected employee to the main employee
        if (responseData.data.employee) {
          setSelectedEmployee(responseData.data.employee.employeeNumber);
          // Set default skill for the main employee
          setTimeout(() => {
            const defaultSkills = getSkillOptionsForEmployee(responseData.data.employee);
            if (defaultSkills.length > 0) {
              setSelectedSkill(defaultSkills[0].value);
            }
          }, 100);
        }
        
        console.log('API Data loaded successfully:', responseData.data);
      } else if (responseData && responseData.employee) {
        // Direct data structure without success wrapper
        setApiData(responseData);
        
        if (responseData.employee) {
          setSelectedEmployee(responseData.employee.employeeNumber);
          // Set default skill for the main employee
          setTimeout(() => {
            const defaultSkills = getSkillOptionsForEmployee(responseData.employee);
            if (defaultSkills.length > 0) {
              setSelectedSkill(defaultSkills[0].value);
            }
          }, 100);
        }
        
        console.log('API Data loaded (direct structure):', responseData);
      } else {
        console.error('Unexpected API response structure:', responseData);
        throw new Error(responseData?.message || 'Invalid response structure');
      }
    } catch (err) {
      console.error('Error loading skill gap data:', err);
      console.error('Error details:', {
        message: err.message,
        response: err.response,
        stack: err.stack
      });
      setError(err.message || err.toString() || 'Failed to load skill gap data');
    } finally {
      setLoading(false);
    }
  };

  // Get available employees for dropdown (employee + employeesList)
  const getEmployeeOptions = () => {

    console.log("....  Set Emp List Start");
    
    if (!apiData) {
      
    console.log("....  Set Emp List END  ");
      
      return [];
    }
    const options = [];
    
    // Add main employee
    if (apiData.employee) {
      options.push({
        value: apiData.employee.employeeNumber,
        label: `${apiData.employee.fullName}`
      });
    }
    
    // Add employees list (direct reports)
    if (apiData.employeesList && apiData.employeesList.length > 0) {
      apiData.employeesList.forEach(emp => {
        options.push({
          value: emp.employeeNumber,
          label: `${emp.fullName} (${emp.job?.title || 'Employee'})`
        });
      });
    }
    
    return options;
  };

  // Get selected employee details
  const getSelectedEmployeeData = () => {
    if (!apiData || !selectedEmployee) return null;
    
    // Check if selected employee is the main employee
    if (apiData.employee && apiData.employee.employeeNumber === selectedEmployee) {
      return apiData.employee;
    }
    
    // Check if selected employee is in employeesList
    if (apiData.employeesList) {
      return apiData.employeesList.find(emp => emp.employeeNumber === selectedEmployee);
    }
    
    return null;
  };

  // Helper function to get skills for a specific employee
  const getSkillOptionsForEmployee = (employeeData) => {
    if (!apiData?.coursesList || !employeeData) return [];
    
    console.log('Getting skills for employee:', employeeData.employeeNumber);
    console.log('Employee division:', employeeData.division);
    
    // Filter courses based on employee's division matching courseDivision
    const relevantCourses = apiData.coursesList.filter(course => {
      const isRelevant = course.courseDivision === employeeData.division;
      if (isRelevant) {
        console.log('Relevant course found:', course.name, 'for division:', course.courseDivision);
      }
      return isRelevant;
    });
    
    console.log('Relevant courses count:', relevantCourses.length);
    
    // Extract unique skills from relevant courses
    const skills = [...new Set(relevantCourses.map(course => course.skill))];
    console.log('Available skills for division:', skills);
    
    return skills.map(skill => ({ value: skill, label: skill }));
  };

  // Get unique skills from courses based on selected employee's division
  const getSkillOptions = () => {
    if (!apiData?.coursesList || !selectedEmployee) return [];
    
    // Get selected employee data
    const selectedEmployeeData = getSelectedEmployeeData();
    if (!selectedEmployeeData) {
      console.log('No employee data found for:', selectedEmployee);
      return [];
    }
    
    return getSkillOptionsForEmployee(selectedEmployeeData);
  };

  // Get courses for selected skill and employee's division
  const getFilteredCourses = () => {
    if (!apiData?.coursesList || !selectedSkill || !selectedEmployee) return [];
    
    // Get selected employee data
    const selectedEmployeeData = getSelectedEmployeeData();
    if (!selectedEmployeeData) return [];
    
    // Filter courses based on both skill and employee's division
    return apiData.coursesList.filter(course => 
      course.skill === selectedSkill && 
      course.courseDivision === selectedEmployeeData.division
    );
  };

  // Get employee courses for selected employee
  const getEmployeeCourses = () => {
    if (!apiData?.employeeCourses || !selectedEmployee) return [];
    
    return apiData.employeeCourses.filter(ec => ec.employeePF === selectedEmployee);
  };

  // Check if a course is assigned to the selected employee (from API or newly assigned)
  const isCourseAssigned = (courseId) => {
    // Check if already assigned from API data
    const assignedFromAPI = getEmployeeCourses().some(ec => ec.courseID === courseId);
    // Check if newly assigned in this session
    const newlyAssigned = assignedCourses.has(`${selectedEmployee}-${courseId}`);
    
    return assignedFromAPI || newlyAssigned;
  };

  // Handle immediate course assignment using the new API
  const handleCourseAssign = async (course) => {
    setLoading(true)
    if (!selectedEmployee || !course) {
      setSubmitError('Please select an employee first.');
      return;
    }

    // Check if course is already assigned
    if (isCourseAssigned(course.id)) {
      setSubmitError('This course is already assigned to the selected employee.');
      return;
    }

    setAssigningCourse(course.id);
    setSubmitError(null);
    setSubmitSuccess(false);

    try {
      // Get the manager PF (logged in user)
      const managerPF = user.employeePF; //user?.employeePF;

      // Prepare the simplified request payload for add-courses API
      const payload = {
        data: [
          {
            employeePF: selectedEmployee,
            courseID: course.id.toString(),
            deleteID: "",
            add: true
          }
        ],
        managerPF: managerPF
      };

      console.log('Assigning course:', course.name, 'to employee:', selectedEmployee);
      console.log('Payload:', payload);
      
      const result = await api.post('/SkillGap/add-courses', payload);
      
      console.log('Course assignment response:', result);

      // Handle response
      let responseData = result;
      if (result.data && typeof result.data === 'object') {
        responseData = result.data;
      }

      // Check for success (adjust based on actual API response structure)
      if (responseData && (responseData.success !== false)) {
        // Mark course as assigned locally
        setAssignedCourses(prev => new Set([...prev, `${selectedEmployee}-${course.id}`]));
        
        // Update API data if response includes updated data
        if (responseData.data) {
          setApiData(responseData.data);
        }
        setLoading(false)

        // Show success popup instead of alert
        setAssignedCourseName(course.name);
        setSuccessPopupOpen(true);
        setRefersh(refersh + 1)
        
        console.log('Course assigned successfully:', course.name);
      } else {
        setLoading(false)
        throw new Error(responseData?.message || 'Failed to assign course');
      }
    } catch (err) {
      console.error(err);
      setLoading(false)
      setSubmitError(`Failed to assign "${course.name}". ${err.message || 'Please try again.'}`);
    } finally {
      setLoading(false)
      setAssigningCourse(null);
    }
  };

  // Handle employee selection change
  const handleEmployeeChange = (event) => {
    const newEmployeeNumber = event.target.value;
    setSelectedEmployee(newEmployeeNumber);
    
    // Clear newly assigned courses when changing employee
    setAssignedCourses(new Set());
    
    // Get the new employee's data and set the first available skill
    const newEmployeeData = apiData.employee?.employeeNumber === newEmployeeNumber 
      ? apiData.employee 
      : apiData.employeesList?.find(emp => emp.employeeNumber === newEmployeeNumber);
    
    if (newEmployeeData) {
      console.log('New employee division:', newEmployeeData.division);
      
      // Get skills for the new employee and set the first one as default
      const newSkills = getSkillOptionsForEmployee(newEmployeeData);
      if (newSkills.length > 0) {
        setSelectedSkill(newSkills[0].value);
        console.log('Auto-selected skill:', newSkills[0].value);
      } else {
        setSelectedSkill('');
        console.log('No skills available for this employee division');
      }
    } else {
      setSelectedSkill('');
    }
    
    console.log('Selected employee changed to:', newEmployeeNumber);
  };

  // Handle skill selection change
  const handleSkillChange = (event) => {
    setSelectedSkill(event.target.value);
  };

  const handleTabChange = (event, newValue) => {
    const tabConfig = getTabConfig();
    const selectedTab = tabConfig.find(tab => tab.value === newValue);
    
    setActiveTab(newValue);
    
    // Check if this is the feedback tab
    if (selectedTab && selectedTab.label === "Feedback") {
      setFeedbackModalOpen(true);
    }
  };

  const handleFeedbackSubmit = (feedback) => {
    console.log('Feedback submitted:', feedback);
  };

  // Success Popup Component
  const SuccessPopup = () => (
    <Dialog
      open={successPopupOpen}
      onClose={() => setSuccessPopupOpen(false)}
      maxWidth="sm"
      fullWidth
      PaperProps={{
        sx: {
          borderRadius: '12px',
          padding: '8px',
        }
      }}
    >
      <DialogTitle sx={{ 
        display: 'flex', 
        justifyContent: 'space-between', 
        alignItems: 'center',
        pb: 2
      }}>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          <CheckCircleIcon sx={{ color: '#4CAF50', fontSize: '2rem' }} />
          <Typography variant="h5" sx={{ fontWeight: 'bold', color: '#06424D' }}>
            Course Assigned Successfully!
          </Typography>
        </Box>
        <IconButton 
          onClick={() => setSuccessPopupOpen(false)}
          sx={{ color: '#666' }}
        >
          <CloseIcon />
        </IconButton>
      </DialogTitle>
      
      <DialogContent sx={{ pt: 0 }}>
        <Typography variant="body1" sx={{ mb: 2, color: '#333' }}>
          The course <strong>"{assignedCourseName}"</strong> has been successfully assigned to the selected employee.
        </Typography>
        <Typography variant="body2" sx={{ color: '#666' }}>
          The employee will be notified about this new course assignment.
        </Typography>
      </DialogContent>
      
      <DialogActions sx={{ px: 3, pb: 3 }}>
        <Button
          onClick={() => setSuccessPopupOpen(false)}
          variant="contained"
          sx={{
            backgroundColor: '#06424D',
            color: 'white',
            px: 4,
            py: 1.5,
            borderRadius: '8px',
            textTransform: 'none',
            fontWeight: 'bold',
            '&:hover': {
              backgroundColor: '#0E7074',
            },
          }}
        >
          Continue
        </Button>
      </DialogActions>
    </Dialog>
  );

  // Course Card Component with proper API data mapping
  const CourseCard = ({ course, index }) => {
    const isAssigned = isCourseAssigned(course.id);
    const isAssigning = assigningCourse === course.id;
    const isNewlyAssigned = assignedCourses.has(`${selectedEmployee}-${course.id}`);
    
    // Map API level to display format
    const getLevelInfo = (apiLevel) => {
      if (!apiLevel) return { level: 'Beginner', color: '#03930b', borderColor: '#abdaae' };
      
      const levelStr = apiLevel.toLowerCase();
      if (levelStr.includes('basic')) {
        return { level: 'Beginner', color: '#03930b', borderColor: '#abdaae' };
      } else if (levelStr.includes('intermediate')) {
        return { level: 'Intermediate', color: '#ED960A', borderColor: '#ECD0A2' };
      } else if (levelStr.includes('advanced')) {
        return { level: 'Advanced', color: '#E2060F', borderColor: '#FBA5A8' };
      } else {
        // Default based on index if level is unclear
        const mockLevels = [
          { level: 'Beginner', color: '#03930b', borderColor: '#abdaae' },
          { level: 'Intermediate', color: '#ED960A', borderColor: '#ECD0A2' },
          { level: 'Advanced', color: '#E2060F', borderColor: '#FBA5A8' }
        ];
        return mockLevels[index % 3];
      }
    };

    const getDomain = (url) => {
      try {
        return new URL(url).hostname.replace('www.', '');
      } catch {
        return '';
      }
    };

    const levelInfo = getLevelInfo(course.level);
    
    // Extract provider from link domain
    const getProviderFromLink = (link) => {
      if (!link) return 'Unknown Provider';
      try {
        const url = new URL(link);
        const hostname = url.hostname.toLowerCase();
        if (hostname.includes('coursera')) return 'Coursera';
        if (hostname.includes('edx')) return 'edX';
        if (hostname.includes('udemy')) return 'Udemy';
        if (hostname.includes('linkedin')) return 'LinkedIn Learning';
        return hostname.replace('www.', '').split('.')[0];
      } catch {
        return 'Unknown Provider';
      }
    };

    // Calculate assigned count for this course
    const getAssignedCount = (courseId) => {
      if (!apiData?.employeeCourses) return 0;
      return apiData.employeeCourses.filter(ec => ec.courseID === courseId).length;
    };

    // Get course duration (mock data since not in API)
    const getDuration = () => {
      const durations = ['2-4 hours', '6-8 hours', '10-15 hours', '3-5 weeks', '1-2 months'];
      return durations[index % durations.length];
    };

    const provider = getProviderFromLink(course.link);
    const assignedCount = getAssignedCount(course.id);
    const duration = getDuration();
    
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
            border: isAssigned ? '2px solid #0E7074' : '1px solid #e0e0e0',
            backgroundColor: isAssigned ? '#f8fff8' : 'white',
            opacity: isAssigning ? 0.7 : 1,
            transition: 'all 0.3s ease',
            '&:hover': {
              boxShadow: '0 4px 12px rgba(0,0,0,0.1)',
              transform: isAssigning ? 'none' : 'translateY(-2px)',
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
              {course.name}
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
                border={`1px solid ${levelInfo.borderColor}`}
              >
                <Typography
                  fontSize={13}
                  fontFamily="Zain"
                  color={levelInfo.color}
                >
                  {levelInfo.level}
                </Typography>

                <Box display="flex" alignItems="flex-end" gap="2.53px">
                  {Array.from({ length: 3 }).map((_, i) => {
                    let activeColor = '#efefef'; // default gray

                    if (levelInfo.level === 'Beginner' && i === 0) activeColor = levelInfo.color;
                    if (levelInfo.level === 'Intermediate' && i < 2) activeColor = levelInfo.color;
                    if (levelInfo.level === 'Advanced') activeColor = levelInfo.color;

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
                <strong>Offered by:</strong> {provider}
              </Typography>
              <Typography variant="body2" color="text.secondary" sx={{ mb: 0.5 }}>
                <strong>Website:</strong>{' '}
                <a
                  href={course.link}
                  target="_blank"
                  rel="noopener noreferrer"
                  style={{ color: '#06424D', textDecoration: 'underline' }}
                >
                  {getDomain(course.link)}
                </a>
              </Typography>
            </Box>

            {/* Actions */}
            <Box sx={{ display: 'flex', justifyContent: 'space-between' }}>
              <Button
                variant="text"
                onClick={() => window.open(course.link, '_blank')}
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
                onClick={() => handleCourseAssign(course)}
                disabled={isAssigning || !selectedEmployee || isAssigned}
                sx={{
                  width: '127px',
                  height: '36px',
                  padding: '9px 16px',
                  border: 'none',
                  borderRadius: '5px',
                  textTransform: 'none',
                  fontSize: '0.8rem',
                  backgroundColor: isAssigned ? '#0E7074' : '#F9F9F9',
                  color: isAssigned ? 'white' : '#000',
                  boxShadow: 'none',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  gap: '8px',
                  '&:hover': {
                    backgroundColor: isAssigned ? '#0E7074' : '#06424D',
                    color: 'white',
                  },
                  '&:disabled': {
                    backgroundColor: isAssigned ? '#0E7074' : '#F9F9F9',
                    color: isAssigned ? 'white' : '#999',
                    opacity: isAssigned ? 1 : 0.6,
                  },
                }}
                endIcon={<CheckCircleIcon sx={{ color: isAssigned ? 'white' : '#DCDCDC' }} />}
              >
                {isAssigning ? (
                  <CircularProgress size={16} sx={{ color: '#666' }} />
                ) : isAssigned ? (
                  'Assigned'
                ) : (
                  'Choose'
                )}
              </Button>
            </Box>
          </CardContent>
        </Card>
      </Grid>
    );
  };

  // Updated renderTabContent function to handle dynamic tab values
  const renderTabContent = () => {
    if (loading) {
      return (
        <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '300px' }}>
          <CircularProgress />
        </Box>
      );
    }

    if (error) {
      return (
        <Alert severity="error" sx={{ mb: 3 }}>
          <Typography variant="h6" gutterBottom>
            Error Loading Data
          </Typography>
          <Typography variant="body2">
            {error}
          </Typography>
          <Button 
            variant="outlined" 
            sx={{ mt: 2 }}
            onClick={() => loadSkillGapData(user.employeePF)}
          >
            Retry
          </Button>
        </Alert>
      );
    }

    // Get current tab configuration to determine which tab is active
    const tabConfig = getTabConfig();
    const currentTab = tabConfig.find(tab => tab.value === activeTab);
    
    if (!currentTab) return null;

    // Handle tab content based on label instead of hardcoded values
    switch (currentTab.label) {
      case "All Report":
        return <ReportsPage apiData={apiData} />;
      
      case "Employee Courses":
        return (
          <Box>
            {/* Error Messages */}
            {submitError && (
              <Alert severity="error" sx={{ mb: 3 }} onClose={() => setSubmitError(null)}>
                <Typography variant="h6" gutterBottom>
                  Assignment Failed
                </Typography>
                <Typography variant="body2">
                  {submitError}
                </Typography>
              </Alert>
            )}

            {/* Page Header with Selected Employee Info */}
            <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
              <Box>
                <Typography 
                  variant="h4" 
                  sx={{ 
                    fontWeight: 'bold',
                    color: '#06424D'
                  }}
                >
                  Employee Courses
                </Typography>
              </Box>
              <Typography
                sx={{
                  fontFamily: 'Zain',
                  fontWeight: 400,
                  fontSize: '15px',
                  lineHeight: '15px',
                  letterSpacing: 0,
                  color: '#000000',
                  textAlign: 'right',
                }}
              >
                Completed profiles {apiData?.progress || 'Loading...'}
              </Typography>
            </Box>

            {/* Simplified Filter Section - Only Employee and Skill */}
            <Grid container spacing={3} sx={{
              display: 'flex',
              padding: '17px 30px 25px 30px',
              alignItems: 'center',
              alignSelf: 'stretch',
              borderRadius: '7px',
              border: '1px solid #EFECEC',
              backgroundColor: '#FFF',
              mb: 4,
            }}>
              {/* Employee Selection */}
              <Grid item xs={12} sm={6}>
                <CustomSelect
                  label="Employee"
                  value={selectedEmployee}
                  onChange={handleEmployeeChange}
                  options={getEmployeeOptions()}
                  placeholder="Select an employee"
                  required
                  labelStyle={{color:"black",fontSize:"20px", fontWeight:'none'}}
                />
              </Grid>

              {/* Skill Selection */}
              <Grid item xs={12} sm={6}>
                <CustomSelect
                  label="Skill"
                  labelStyle={{color:"black",fontSize:"20px", fontWeight:'none'}}
                  value={selectedSkill}
                  onChange={handleSkillChange}
                  options={getSkillOptions()}
                  placeholder="Select a skill"
                  disabled={!selectedEmployee}
                  required
                />
              </Grid>
            </Grid>

            {/* Course Display */}
            {selectedEmployee && selectedSkill && (
              <Box sx={{ mb: 4 }}>
                <Typography 
                  variant="h4" 
                  sx={{ 
                    fontWeight: 'bold',
                    color: '#000000',
                    mb: 1,
                    fontSize: '2rem'
                  }}
                >
                  {selectedSkill} Courses
                </Typography>
                
                <Typography 
                  variant="h6" 
                  sx={{ 
                    fontWeight: 'bold',
                    color: '#000000',
                    mb: 3,
                    mt: 2,
                    fontSize: '1.25rem'
                  }}
                >
                  Available Courses ({getFilteredCourses().length})
                </Typography>
                
                <Grid container spacing={3} sx={{ mb: 4 }}>
                  {getFilteredCourses().map((course, index) => (
                    <CourseCard 
                      key={course.id} 
                      course={course} 
                      index={index}
                    />
                  ))}
                </Grid>

                {getFilteredCourses().length === 0 && (
                  <Alert severity="info" sx={{ mt: 2 }}>
                    No courses found for the selected skill: {selectedSkill}
                  </Alert>
                )}
              </Box>
            )}
          </Box>
        );

      case "Direct Report":
        return <DirectReportTab apiData={apiData} />;

        case "Courses":
          // This tab will only render if user has permission (6,10)
          return <CoursesTab apiData={apiData} />;
        case "EmployeesTab":
          // This tab will only render if user has permission (6,10)
          return <EmployeeTab apiData={apiData} />;
        
      case "Feedback":
        return null; // Handled by modal

      default:
        return null;
    }
  };

  return (
    <Box sx={{ flexGrow: 1, minHeight: '100vh' }}>
      {/* Main Header */}
      <Header 
        title={headerTitle}
        showBackButton={true}
        backgroundColor="linear-gradient(90deg, #06424D 0%, #189C8D 100%)"
      />

      {/* Secondary Navigation */}
      <Box sx={{ backgroundColor: '#06424D', borderBottom: '1px solid #51AFAD' }}>
        <Container maxWidth={false} sx={{ maxWidth: '1800px' }}>
          <Tabs
            value={activeTab}
            onChange={handleTabChange}
            sx={{
              '& .MuiTab-root': {
                color: 'rgba(255, 255, 255, 0.7)',
                textTransform: 'none',
                fontWeight: 500,
                fontSize: '0.95rem',
                minHeight: 60,
                '&.Mui-selected': {
                  color: 'white',
                },
              },
              '& .MuiTabs-indicator': {
                backgroundColor: '#189C8D',
                height: 3,
              },
            }}
          >
            {getTabConfig().map((tab, index) => (
              <Tab 
                key={index}
                icon={tab.icon} 
                label={tab.label}
                iconPosition="start"
                sx={{ gap: 1 }}
                value={tab.value}
              />
            ))}
          </Tabs>
        </Container>
      </Box>

      {/* Main Content */}
      <Container maxWidth={false} sx={{ maxWidth: '1800px', py: 4 }}>
        {renderTabContent()}

        {/* Footer */}
        <Box sx={{ textAlign: 'center', mt: 6, py: 3 }}>
          <Typography 
            variant="body2" 
            sx={{ 
              color: '#666',
              fontSize: '0.875rem'
            }}
          >
            © 2025 Copyright Zain. All rights reserved
          </Typography>
        </Box>
      </Container>

      {/* Success Popup */}
      <SuccessPopup />

      {/* Feedback Modal */}
      <FeedbackModal
        open={feedbackModalOpen}
        onClose={() => {
          setFeedbackModalOpen(false)
          setActiveTab(0)
        }}
        onSubmit={handleFeedbackSubmit}
      />
    </Box>
  );
};

export default SkillGapPage;