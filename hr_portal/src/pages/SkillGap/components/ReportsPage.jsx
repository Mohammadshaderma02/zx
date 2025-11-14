import React, { useState, useEffect, useRef } from 'react';
import {
  Box,
  Container,
  Typography,
  Grid,
  Card,
  CardContent,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Checkbox,
  FormControlLabel,
  Alert,
  Divider,
  Link,
  CircularProgress,
} from '@mui/material';
import { Pie } from 'recharts';
import { PieChart, Cell, ResponsiveContainer, Legend, Tooltip } from 'recharts';
 import CustomSelect from '../../../components/CustomSelect';  
import { useAuth } from '../../../contexts/AuthContext';  
import api from '../../../services/api';  

const ReportsPage = () => {
  const { user, hasPermission } = useAuth();
  
  // State for API data (same structure as original)
  const [employee, setEmployee] = useState(null);
  const [employees, setEmployees] = useState([]);
  const [subEmployees, setSubEmployees] = useState([]);
  const [courses, setCourses] = useState([]);
  const [employeeCourses, setEmployeeCourses] = useState([]);
  const [profiles, setProfiles] = useState([]);
  const [myProfile, setMyProfile] = useState(null);
  const [profilesCourses, setProfilesCourses] = useState([]);
  const [viewModel, setViewModel] = useState(null);
  
  // UI State
  const [selectedProfile, setSelectedProfile] = useState('');
  const [selectedEmployee, setSelectedEmployee] = useState('');
  const [isManager, setIsManager] = useState(false);
  const [division, setDivision] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [success, setSuccess] = useState(null);
  
  // Modal states
  const [approveModalOpen, setApproveModalOpen] = useState(false);
  const [rejectModalOpen, setRejectModalOpen] = useState(false);
  const [rejectionReason, setRejectionReason] = useState('');
  const [sendToHR, setSendToHR] = useState(false);
  const [currentProfileId, setCurrentProfileId] = useState('');
  const [isApproved, setIsApproved] = useState(false);
  
  // Chart data
  const [chartData, setChartData] = useState([]);
  
  // Chart colors (matching original office.Kilter6 scheme)
  const CHART_COLORS = [
    '#1f77b4', '#ff7f0e', '#2ca02c', '#d62728', '#9467bd', '#8c564b'
  ];

  // Check if user is director on component mount
  useEffect(() => {
    // Check director access (equivalent to CanAccess(isDirector: true))
    if (!user?.isDirector && !hasPermission('director')) {
      setError('Access denied. Director access required.');
      return;
    }
    
    loadAllReportsData();
  }, [user]);

  // Main function to load all reports data (equivalent to AllReports() action)
  const loadAllReportsData = async () => {
    setLoading(true);
    setError(null);

    try {
      const employeeNumber = user?.employeePF || 'J000490'; // Director level
      
      // Step 1: Load main employee data
      console.log('Loading main data for director:', employeeNumber);
      const mainResult = await api.get(`/SkillGap/view-data/${employeeNumber}`);
      
      let mainData = mainResult;
      if (mainResult.data && typeof mainResult.data === 'object') {
        mainData = mainResult.data;
      }
      
      if (mainData && mainData.success && mainData.data) {
        const data = mainData.data;
        setEmployee(data.employee);
        setEmployees(data.employeesList || []);
        setCourses(data.coursesList || []);
        setEmployeeCourses(data.employeeCourses || []);
        setIsManager(data.isManager || false);
        setDivision(data.employee?.division || '');
        
        // Create initial view model
        let currentViewModel = {
          employee: data.employee,
          employeesList: data.employeesList || [],
          subEmployeesList: data.subEmployeesList || [],
          coursesList: data.coursesList || [],
          employeeCourses: data.employeeCourses || [],
          profiles: [],
          profilesCourses: [],
          myProfile: null,
          progress: data.progress || '',
          canSubmit: data.canSubmit || false,
          isManager: data.isManager || false,
          isDirector: data.isDirector || false,
          addCourses: data.addCourses || []
        };
        
        // Step 2: Get profiles for this director (equivalent to GetProfiles())
        console.log('Loading profiles for director:', employeeNumber);
        const profilesResult = await api.get(`/SkillGap/profiles/${employeeNumber}`);
        
        let profilesData = profilesResult;
        if (profilesResult.data && typeof profilesResult.data === 'object') {
          profilesData = profilesResult.data;
        }
        
        if (profilesData && profilesData.success && profilesData.data) {
          setProfiles(profilesData.data);
          currentViewModel.profiles = profilesData.data;
          console.log('Profiles loaded:', profilesData.data);
          
          // Step 3: Get profile courses (equivalent to GetProfilesCourses())
          if (profilesData.data.length > 0) {
            console.log('Loading profile courses for profiles');
            const profilesCoursesResult = await api.post('/SkillGap/profiles-courses', profilesData.data);
            
            let profilesCoursesData = profilesCoursesResult;
            if (profilesCoursesResult.data && typeof profilesCoursesResult.data === 'object') {
              profilesCoursesData = profilesCoursesResult.data;
            }
            
            if (profilesCoursesData && profilesCoursesData.success && profilesCoursesData.data) {
              setProfilesCourses(profilesCoursesData.data);
              currentViewModel.profilesCourses = profilesCoursesData.data;
              console.log('Profiles courses loaded:', profilesCoursesData.data);
            }
          }
        }
        
        // Step 4: Get my profile (equivalent to GetMyProfile())
        console.log('Loading my profile for director:', employeeNumber);
        const myProfileResult = await api.get(`/SkillGap/my-profile/${employeeNumber}`);
        
        let myProfileData = myProfileResult;
        if (myProfileResult.data && typeof myProfileResult.data === 'object') {
          myProfileData = myProfileResult.data;
        }
        
        if (myProfileData && myProfileData.success && myProfileData.data) {
          setMyProfile(myProfileData.data);
          currentViewModel.myProfile = myProfileData.data;
          console.log('My profile loaded:', myProfileData.data);
        }
        
        // Step 5: Get sub employees list (equivalent to GetSubEmployeesList())
        console.log('Loading sub employees list');
        const subEmployeesResult = await api.post('/SkillGap/sub-employees', currentViewModel);
        
        let subEmployeesData = subEmployeesResult;
        if (subEmployeesResult.data && typeof subEmployeesResult.data === 'object') {
          subEmployeesData = subEmployeesResult.data;
        }
        
        if (subEmployeesData && subEmployeesData.success && subEmployeesData.data) {
          setSubEmployees(subEmployeesData.data.subEmployeesList || []);
          currentViewModel.subEmployeesList = subEmployeesData.data.subEmployeesList || [];
          
          // Update other data if returned
          if (subEmployeesData.data.employeeCourses) {
            setEmployeeCourses(subEmployeesData.data.employeeCourses);
            currentViewModel.employeeCourses = subEmployeesData.data.employeeCourses;
          }
          
          console.log('Sub employees loaded:', subEmployeesData.data.subEmployeesList);
        }
        
        // Set final view model
        setViewModel(currentViewModel);
        
        // Setup UI after all data is loaded (equivalent to JavaScript initialization)
        if (!currentViewModel.isManager) {
          setupProfileDropdown(currentViewModel);
          generateReport(currentViewModel.employeeCourses, currentViewModel.coursesList);
        }
        
        console.log('All reports data loaded successfully');
      } else {
        throw new Error(mainData?.message || 'Invalid response structure');
      }
    } catch (err) {
      console.error('Error loading all reports data:', err);
      setError(err.message || 'Failed to load reports data');
    } finally {
      setLoading(false);
    }
  };

  // Setup profile dropdown (equivalent to setProfile() JavaScript function)
  const setupProfileDropdown = (viewModelData) => {
    const profileOptions = [];
    
    // Add my profile if it exists (equivalent to _employee && _myProfile check)
    if (viewModelData.employee && viewModelData.myProfile) {
      profileOptions.push({
        value: `${viewModelData.employee.employeeNumber}|${viewModelData.myProfile.isApproved}|${viewModelData.myProfile.id}`,
        label: viewModelData.employee.fullName
      });
    }
    
    // Add other profiles (equivalent to _profiles loop)
    if (viewModelData.profiles && viewModelData.profiles.length > 0) {
      viewModelData.profiles.forEach(profile => {
        // Find employee info for this profile (equivalent to _emp_info filter)
        const empInfo = viewModelData.employeesList?.find(x => x.employeeNumber === profile.managerPF);
        if (empInfo) {
          profileOptions.push({
            value: `${empInfo.employeeNumber}|${profile.isApproved}|${profile.id}`,
            label: empInfo.fullName
          });
        }
      });
    }
    
    console.log('Profile options setup:', profileOptions);
    
    // Auto-select first profile if available (equivalent to jQuery initialization)
    if (profileOptions.length > 0) {
      setSelectedProfile(profileOptions[0].value);
      const [employeeNumber, approved, profileId] = profileOptions[0].value.split('|');
      setCurrentProfileId(profileId);
      setIsApproved(approved === 'true');
      
      // Trigger initial profile selection (equivalent to .change() event)
      handleProfileChange({ target: { value: profileOptions[0].value } });
    }
  };

  // Handle profile selection change (equivalent to .js-select-profile.change() event)
  const handleProfileChange = (event) => {
    const value = event.target.value;
    setSelectedProfile(value);
    
    const [managerNumber, approved, profileId] = value.split('|');
    setCurrentProfileId(profileId);
    setIsApproved(approved === 'true');
    
    console.log('Profile changed to:', { managerNumber, approved, profileId });
    
    // Call getEmployeeCourses (equivalent to original function call)
    getEmployeeCourses(managerNumber, approved === 'true');
  };

  // Get employee courses (equivalent to getEmployeeCourses() JavaScript function)
  const getEmployeeCourses = (manager, isApprovedStatus) => {
    console.log('Getting employee courses for manager:', manager, 'isApproved:', isApprovedStatus);
    
    // Show/hide approval buttons based on approval status
    setIsApproved(isApprovedStatus);
    
    // Clear previous content and set minimum height (equivalent to jQuery operations)
    // This is handled by React state and re-rendering
    
    // Filter sub employees by manager (equivalent to SupervisorNumber check)
    const filteredSubEmployees = subEmployees.filter(emp => emp.supervisorNumber === manager);
    
    console.log('Filtered sub employees:', filteredSubEmployees);
    
    // The actual rendering is handled by React in the render function
    // This filtering result will be used by getCurrentSubEmployees()
    
    return filteredSubEmployees;
  };

  // Get employee course details (equivalent to getEmployeeCourse() JavaScript function)
  const getEmployeeCourseDetails = (employeePF) => {
    console.log('Getting course details for employee:', employeePF);
    
    // Find employee info (equivalent to _emp_info filter)
    const empInfo = subEmployees.find(x => x.employeeNumber === employeePF);
    if (!empInfo) {
      console.log('Employee not found in sub employees:', employeePF);
      return null;
    }
    
    // Get employee courses (equivalent to _emp_courses filter)
    const empCourses = employeeCourses.filter(x => x.employeePF === employeePF);
    const total = empCourses ? empCourses.length : 0;
    
    console.log('Employee courses for', employeePF, ':', empCourses);
    
    // Build course details (equivalent to _courses_info filter and content building)
    const courseDetails = empCourses.map(ec => {
      // If the course object is embedded in employeeCourses, use it
      if (ec.course) {
        return ec.course;
      }
      // Otherwise, find it in the courses list (equivalent to _courses.filter)
      const courseInfo = courses.find(x => x.id === ec.courseID);
      return courseInfo;
    }).filter(Boolean);
    
    console.log('Course details for', employeePF, ':', courseDetails);
    
    return {
      employee: empInfo,
      courses: courseDetails,
      total: total,
      // Additional data for rendering (equivalent to original variables)
      employeePF: employeePF
    };
  };

  // Generate chart report (equivalent to getReport() JavaScript function)
  const generateReport = (empCourses, coursesList) => {
    console.log('Generating report with:', { empCourses, coursesList });
    
    const reportName = [];
    const reportCount = [];
    const coursesFilter = [];
    
    // Build courses filter (equivalent to _courses_filter.push)
    for (let i = 0; i < empCourses.length; i++) {
      const courseInfo = coursesList.find(x => x.id === empCourses[i].courseID);
      if (courseInfo) {
        coursesFilter.push(courseInfo);
      }
    }
    
    // Get unique areas (equivalent to _courses_area_filter)
    const coursesAreaFilter = coursesFilter
      .map(item => item.area)
      .filter((value, index, self) => self.indexOf(value) === index);
    
    // Build chart data (equivalent to report building loop)
    for (let i = 0; i < coursesAreaFilter.length; i++) {
      const area = coursesAreaFilter[i];
      reportName.push(area.toString());
      const count = coursesFilter.filter(x => x.area === area).length;
      reportCount.push(count);
    }
    
    // Create chart data in format expected by Recharts
    const chartData = reportName.map((name, index) => ({
      name: name,
      value: reportCount[index],
    }));
    
    console.log('Chart data generated:', chartData);
    setChartData(chartData);
  };

  // Get profile options for dropdown (equivalent to profile options building)
  const getProfileOptions = () => {
    const options = [];
    
    // Add my profile if it exists (equivalent to _employee && _myProfile check)
    if (employee && myProfile) {
      options.push({
        value: `${employee.employeeNumber}|${myProfile.isApproved}|${myProfile.id}`,
        label: employee.fullName
      });
    }
    
    // Add other profiles (equivalent to _profiles loop)
    if (profiles && profiles.length > 0) {
      profiles.forEach(profile => {
        // Find employee info (equivalent to _emp_info filter)
        const empInfo = employees.find(x => x.employeeNumber === profile.managerPF);
        if (empInfo) {
          options.push({
            value: `${empInfo.employeeNumber}|${profile.isApproved}|${profile.id}`,
            label: empInfo.fullName
          });
        }
      });
    }
    
    return options;
  };

  // Get current manager's sub employees (equivalent to filtered display logic)
  const getCurrentSubEmployees = () => {
    if (!selectedProfile) return [];
    
    const [managerNumber] = selectedProfile.split('|');
    
    // Filter sub employees by supervisor (equivalent to SupervisorNumber check)
    const filteredEmployees = subEmployees.filter(emp => emp.supervisorNumber === managerNumber);
    
    console.log('Current sub employees for manager', managerNumber, ':', filteredEmployees);
    return filteredEmployees;
  };

  // Helper function to update state from API response
  const updateStateFromResponse = (responseData) => {
    if (responseData.employee) setEmployee(responseData.employee);
    if (responseData.employeesList) setEmployees(responseData.employeesList);
    if (responseData.subEmployeesList) setSubEmployees(responseData.subEmployeesList);
    if (responseData.coursesList) setCourses(responseData.coursesList);
    if (responseData.employeeCourses) setEmployeeCourses(responseData.employeeCourses);
    if (responseData.profilesCourses) setProfilesCourses(responseData.profilesCourses);
    if (responseData.myProfile) setMyProfile(responseData.myProfile);
    if (responseData.profiles) setProfiles(responseData.profiles);
    if (responseData.isManager !== undefined) setIsManager(responseData.isManager);
    
    // Update view model
    setViewModel(responseData);
  };

  // Handle approve (equivalent to form submission to ApproveProfile)
  const handleApprove = async () => {
    setLoading(true);
    try {
      // Prepare the request body with complete viewModel and profile ID
      const requestBody = {
        viewModel: {
          employee: employee,
          employeesList: employees,
          subEmployeesList: subEmployees,
          coursesList: courses,
          employeeCourses: employeeCourses,
          profilesCourses: profilesCourses,
          myProfile: myProfile,
          profiles: profiles,
          progress: viewModel?.progress || '',
          canSubmit: viewModel?.canSubmit || false,
          addCourses: viewModel?.addCourses || []
        },
        id: parseInt(currentProfileId)
      };

      console.log('Approving profile with request:', requestBody);
      
      const result = await api.post('/SkillGap/approve-profile', requestBody);
      
      console.log('Approve response:', result);
      
      let responseData = result;
      if (result.data && typeof result.data === 'object') {
        responseData = result.data;
      }
      
      if (responseData && responseData.success) {
        setSuccess(responseData.message || 'Profile approved successfully');
        setApproveModalOpen(false);
        
        // Update local data with response data
        if (responseData.data) {
          updateStateFromResponse(responseData.data);
        }
        
        // Reload data to reflect changes
        await loadAllReportsData();
      } else {
        throw new Error(responseData?.message || 'Failed to approve profile');
      }
    } catch (err) {
      console.error('Error approving profile:', err);
      setError(err.message || 'Failed to approve profile');
    } finally {
      setLoading(false);
    }
  };

  // Handle reject (equivalent to form submission to RejectProfile)
  const handleReject = async () => {
    setLoading(true);
    try {
      // Prepare the request body with complete viewModel, profile ID, and rejection details
      const requestBody = {
        viewModel: {
          employee: employee,
          employeesList: employees,
          subEmployeesList: subEmployees,
          coursesList: courses,
          employeeCourses: employeeCourses,
          profilesCourses: profilesCourses,
          myProfile: myProfile,
          profiles: profiles,
          progress: viewModel?.progress || '',
          canSubmit: viewModel?.canSubmit || false,
          addCourses: viewModel?.addCourses || []
        },
        id: parseInt(currentProfileId),
        rejectionReason: rejectionReason,
        sendToHR: sendToHR
      };

      console.log('Rejecting profile with request:', requestBody);
      
      const result = await api.post('/SkillGap/reject-profile', requestBody);
      
      console.log('Reject response:', result);
      
      let responseData = result;
      if (result.data && typeof result.data === 'object') {
        responseData = result.data;
      }
      
      if (responseData && responseData.success) {
        setSuccess(responseData.message || 'Profile rejected successfully');
        setRejectModalOpen(false);
        setRejectionReason('');
        setSendToHR(false);
        
        // Update local data with response data
        if (responseData.data) {
          updateStateFromResponse(responseData.data);
        }
        
        // Reload data to reflect changes
        await loadAllReportsData();
      } else {
        throw new Error(responseData?.message || 'Failed to reject profile');
      }
    } catch (err) {
      console.error('Error rejecting profile:', err);
      setError(err.message || 'Failed to reject profile');
    } finally {
      setLoading(false);
    }
  };

  // Custom tooltip for pie chart (equivalent to Chart.js tooltip formatter)
  const CustomTooltip = ({ active, payload, label }) => {
    if (active && payload && payload.length) {
      const data = payload[0];
      const total = chartData.reduce((sum, item) => sum + item.value, 0);
      const percentage = ((data.value * 100) / total).toFixed(0);
      
      // Equivalent to original tooltip format: "(value) percentage%"
      return (
        <Box sx={{ 
          backgroundColor: 'white', 
          p: 1, 
          border: '1px solid #ccc',
          borderRadius: 1
        }}>
          <Typography variant="body2">
            {data.payload.name}: ({data.value}) {percentage}%
          </Typography>
        </Box>
      );
    }
    return null;
  };

  // Check director access and show error if not authorized
  if (!user?.isDirector && !hasPermission('director')) {
    return (
      <Box sx={{ flexGrow: 1, minHeight: '100vh' }}>
      
        <Container maxWidth={false} sx={{ maxWidth: '1800px', py: 4 }}>
          <Alert severity="error">
            <Typography variant="h6">Access Denied</Typography>
            <Typography variant="body2">
              Director access is required to view this page.
            </Typography>
          </Alert>
        </Container>
      </Box>
    );
  }

  if (loading) {
    return (
      <Box sx={{ flexGrow: 1, minHeight: '100vh' }}>
    
        <Container maxWidth={false} sx={{ maxWidth: '1800px', py: 4 }}>
          <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '300px' }}>
            <CircularProgress />
            <Typography variant="h6" sx={{ ml: 2 }}>
              Loading reports data...
            </Typography>
          </Box>
        </Container>
      </Box>
    );
  }

  return (
    <Box sx={{ flexGrow: 1, minHeight: '100vh' }}>
 

      <Container maxWidth={false} sx={{ maxWidth: '1800px', py: 4 }}>
        {/* Success/Error Messages (equivalent to TempData alerts) */}
        {success && (
          <Alert 
            severity="success" 
            sx={{ 
              mb: 3,
              borderRadius: '7px',
              backgroundColor: '#d4edda',
              borderColor: '#c3e6cb',
              color: '#155724'
            }} 
            onClose={() => setSuccess(null)}
          >
            {success}
          </Alert>
        )}
        
        {error && (
          <Alert 
            severity="error" 
            sx={{ 
              mb: 3,
              borderRadius: '7px',
              backgroundColor: '#f8d7da',
              borderColor: '#f5c6cb',
              color: '#721c24'
            }} 
            onClose={() => setError(null)}
          >
            {error}
          </Alert>
        )}

        <Box className="row">
          <Box className="col-sm-12">
            {/* Profile Selection Row */}
            <Box className="row" sx={{ mb: 3 }}>
              <Box className="col-sm-9">
                {/* Empty space for alignment */}
              </Box>
              <Box className="col-sm-3">
                <Box className="form-group mt-24">
                  <CustomSelect
                    label=""
                    value={selectedProfile}
                    onChange={handleProfileChange}
                    options={getProfileOptions()}
                    placeholder="Select a profile"
                    size="small"
                    sx={{
                      '& .MuiOutlinedInput-root': {
                        borderRadius: '4px',
                        backgroundColor: 'white'
                      }
                    }}
                  />
                </Box>
              </Box>
            </Box>

            {/* Main Content Row */}
            <Box className="row">
              {/* Left Content Area (equivalent to col-lg-9) */}
              <Box className="col-lg-9">
                <Box className="inner-container">
                  <Box className="tender-form" sx={{ minHeight: 'auto' }}>
                    <Box className="row">
                      <Box className="col-sm-12">
                        <Box className="course-container report" sx={{ minHeight: '400px', p: 3 }}>
                          {!selectedProfile ? (
                            <Box sx={{ textAlign: 'center', py: 6 }}>
                              <Typography variant="body2" color="text.secondary" component="small">
                                Select option to view data
                              </Typography>
                            </Box>
                          ) : (
                            <Box>
                              {/* Render employee courses */}
                              {getCurrentSubEmployees().map(emp => {
                                const empDetails = getEmployeeCourseDetails(emp.employeeNumber);
                                if (!empDetails) return null;
                                
                                return (
                                  <Box key={emp.employeeNumber}>
                                    {/* Employee Header */}
                                    <Box className="row">
                                      <Box className="col-sm-12">
                                        <Typography variant="h4" component="h2" sx={{ mb: 1, fontWeight: 'bold' }}>
                                          {empDetails.employee.fullName}
                                        </Typography>
                                        <Box className="report-emp-details" sx={{ mb: 2 }}>
                                          <Typography component="label" variant="body2" color="text.secondary">
                                            {empDetails.employee.division}
                                          </Typography>
                                          <Typography component="span" variant="body2" color="text.secondary" sx={{ mx: 1 }}>
                                            |
                                          </Typography>
                                          <Typography component="label" variant="body2" color="text.secondary">
                                            PF: {emp.employeeNumber}
                                          </Typography>
                                          <Typography 
                                            component="label" 
                                            variant="body2" 
                                            sx={{ fontWeight: 'bold', float: 'right' }}
                                            className="f-right"
                                          >
                                            Total: {empDetails.total}
                                          </Typography>
                                        </Box>
                                        <Divider component="hr" />
                                      </Box>
                                    </Box>

                                    {/* Employee Courses */}
                                    {empDetails.courses.map((course, index) => (
                                      <Box key={index} className="row mb-24" sx={{ mb: 3 }}>
                                        {/* Course Name */}
                                        <Box className="col-sm-4">
                                          <Typography variant="h6" component="h4" sx={{ fontWeight: 'bold', mb: 1 }}>
                                            Course Name:
                                          </Typography>
                                          <Typography component="label" variant="body2">
                                            {course.name}
                                          </Typography>
                                        </Box>
                                        {/* Course Level */}
                                        <Box className="col-sm-2">
                                          <Typography variant="h6" component="h4" sx={{ fontWeight: 'bold', mb: 1 }}>
                                            Course Level:
                                          </Typography>
                                          <Typography component="label" variant="body2">
                                            {course.level}
                                          </Typography>
                                        </Box>
                                        {/* Course Skills */}
                                        <Box className="col-sm-4">
                                          <Typography variant="h6" component="h4" sx={{ fontWeight: 'bold', mb: 1 }}>
                                            Course Skills:
                                          </Typography>
                                          <Typography component="label" variant="body2">
                                            {course.skill}
                                          </Typography>
                                        </Box>
                                        {/* Learn More Link */}
                                        <Box className="col-sm-2">
                                          <Typography component="label">
                                            <Link 
                                              href={course.link} 
                                              target="_blank" 
                                              rel="noopener noreferrer"
                                              sx={{ color: '#06424D' }}
                                            >
                                              Learn more
                                            </Link>
                                          </Typography>
                                        </Box>
                                      </Box>
                                    ))}
                                  </Box>
                                );
                              })}
                            </Box>
                          )}
                        </Box>
                      </Box>

                      {/* Action Buttons */}
                      <Box 
                        className={`col-sm-12 course-submit mt-24 ${isApproved ? 'hidden' : ''}`}
                        sx={{ 
                          display: selectedProfile && !isApproved ? 'block' : 'none',
                          mt: 3
                        }}
                      >
                        <Button
                          variant="contained"
                          onClick={() => setApproveModalOpen(true)}
                          className="btn btn-pink mx-5"
                          sx={{
                            backgroundColor: '#e91e63',
                            color: 'white',
                            mr: 2,
                            px: 3,
                            py: 1,
                            borderRadius: '4px',
                            textTransform: 'none',
                            '&:hover': { 
                              backgroundColor: '#c2185b'
                            }
                          }}
                        >
                          Approve
                        </Button>
                        <Button
                          variant="outlined"
                          onClick={() => setRejectModalOpen(true)}
                          className="btn btn-pink-empty mx-5"
                          sx={{
                            borderColor: '#e91e63',
                            color: '#e91e63',
                            px: 3,
                            py: 1,
                            borderRadius: '4px',
                            textTransform: 'none',
                            '&:hover': { 
                              borderColor: '#c2185b',
                              backgroundColor: 'rgba(233, 30, 99, 0.04)'
                            }
                          }}
                        >
                          Reject
                        </Button>
                      </Box>
                    </Box>
                  </Box>
                </Box>
              </Box>

              {/* Right Chart Area (equivalent to col-lg-3) */}
              <Box className="col-lg-3">
                <Box className="chart-container" sx={{ minHeight: '650px' }}>
                  <Box className="chart-content" sx={{ height: '100%', p: 2 }}>
                    {chartData.length > 0 ? (
                      <ResponsiveContainer width="100%" height="100%">
                        <PieChart>
                          <Pie
                            data={chartData}
                            cx="50%"
                            cy="50%"
                            outerRadius={80}
                            innerRadius={12}
                            paddingAngle={5}
                            dataKey="value"
                            label={({ value, name }) => {
                              const total = chartData.reduce((sum, item) => sum + item.value, 0);
                              const percentage = ((value * 100) / total).toFixed(0);
                              return `(${value}) ${percentage}%`;
                            }}
                          >
                            {chartData.map((entry, index) => (
                              <Cell 
                                key={`cell-${index}`} 
                                fill={CHART_COLORS[index % CHART_COLORS.length]} 
                              />
                            ))}
                          </Pie>
                          <Tooltip content={<CustomTooltip />} />
                          <Legend 
                            verticalAlign="bottom"
                            align="start"
                            wrapperStyle={{ fontSize: '10px' }}
                            iconType="circle"
                          />
                        </PieChart>
                      </ResponsiveContainer>
                    ) : (
                      <Box sx={{ 
                        display: 'flex', 
                        alignItems: 'center', 
                        justifyContent: 'center',
                        height: '100%'
                      }}>
                        <Typography variant="body2" color="text.secondary">
                          No data available for chart
                        </Typography>
                      </Box>
                    )}
                  </Box>
                </Box>
              </Box>
            </Box>
          </Box>
        </Box>
      </Container>

      {/* Approve Modal (equivalent to approve_modal) */}
      <Dialog
        open={approveModalOpen}
        onClose={() => setApproveModalOpen(false)}
        maxWidth="sm"
        fullWidth
        className="modal fade modal-center"
        PaperProps={{
          sx: {
            borderRadius: '6px',
            boxShadow: '0 4px 20px rgba(0,0,0,0.15)'
          }
        }}
      >
        <Box className="modal-content">
          <Box className="modal-body" sx={{ p: 4, textAlign: 'center' }}>
            <Typography variant="h4" component="h2" sx={{ mb: 2, fontWeight: 'bold', color: '#333' }}>
              Confirm Approve
            </Typography>
            <Typography variant="body1" component="p" sx={{ mb: 4, color: '#666' }}>
              Are you sure you want to approve this profile?
            </Typography>
            <Box className="mt-56" sx={{ mt: 4 }}>
              <Button
                onClick={handleApprove}
                variant="contained"
                disabled={loading}
                className="btn btn-pink save-courses"
                sx={{
                  backgroundColor: '#e91e63',
                  color: 'white',
                  mr: 2,
                  px: 4,
                  py: 1.5,
                  borderRadius: '4px',
                  textTransform: 'none',
                  minWidth: '100px',
                  '&:hover': { 
                    backgroundColor: '#c2185b'
                  },
                  '&:disabled': {
                    backgroundColor: '#ccc'
                  }
                }}
              >
                {loading ? <CircularProgress size={20} color="inherit" /> : 'OK'}
              </Button>
              <Button
                onClick={() => setApproveModalOpen(false)}
                variant="outlined"
                className="btn btn-pink-empty"
                sx={{
                  borderColor: '#e91e63',
                  color: '#e91e63',
                  px: 4,
                  py: 1.5,
                  borderRadius: '4px',
                  textTransform: 'none',
                  minWidth: '100px',
                  '&:hover': { 
                    borderColor: '#c2185b',
                    backgroundColor: 'rgba(233, 30, 99, 0.04)'
                  }
                }}
              >
                Cancel
              </Button>
            </Box>
          </Box>
        </Box>
      </Dialog>

      {/* Reject Modal (equivalent to reject_modal) */}
      <Dialog
        open={rejectModalOpen}
        onClose={() => setRejectModalOpen(false)}
        maxWidth="sm"
        fullWidth
        className="modal fade modal-center"
        PaperProps={{
          sx: {
            borderRadius: '6px',
            boxShadow: '0 4px 20px rgba(0,0,0,0.15)'
          }
        }}
      >
        <Box className="modal-content">
          <Box className="modal-body p-24" sx={{ p: 3 }}>
            <Typography variant="h4" component="h2" sx={{ mb: 3, fontWeight: 'bold', color: '#333' }}>
              Rejection Reason
            </Typography>
            <Box className="mt-24" sx={{ mb: 3 }}>
              <TextField
                fullWidth
                multiline
                rows={4}
                value={rejectionReason}
                onChange={(e) => setRejectionReason(e.target.value)}
                required
                placeholder="Enter rejection reason..."
                className="form-control"
                id="rejectionreason"
                variant="outlined"
                sx={{
                  '& .MuiOutlinedInput-root': {
                    borderRadius: '4px',
                    backgroundColor: 'white'
                  }
                }}
              />
            </Box>
            <Box className="mt-24 text-left" sx={{ mb: 3, textAlign: 'left' }}>
              <Box className="checkbox-container">
                <FormControlLabel
                  control={
                    <Checkbox
                      checked={sendToHR}
                      onChange={(e) => setSendToHR(e.target.checked)}
                      id="sendtohr"
                      sx={{ 
                        color: '#28a745',
                        '&.Mui-checked': {
                          color: '#28a745'
                        }
                      }}
                    />
                  }
                  label="Also send to Learning and Development team?"
                  sx={{ 
                    '& .MuiFormControlLabel-label': {
                      fontSize: '14px',
                      color: '#333'
                    }
                  }}
                />
              </Box>
            </Box>
            <Box className="mt-56" sx={{ mt: 4, textAlign: 'center' }}>
              <Button
                onClick={handleReject}
                variant="contained"
                disabled={loading || !rejectionReason.trim()}
                className="btn btn-pink save-courses"
                sx={{
                  backgroundColor: '#e91e63',
                  color: 'white',
                  mr: 2,
                  px: 4,
                  py: 1.5,
                  borderRadius: '4px',
                  textTransform: 'none',
                  minWidth: '100px',
                  '&:hover': { 
                    backgroundColor: '#c2185b'
                  },
                  '&:disabled': {
                    backgroundColor: '#ccc'
                  }
                }}
              >
                {loading ? <CircularProgress size={20} color="inherit" /> : 'OK'}
              </Button>
              <Button
                onClick={() => {
                  setRejectModalOpen(false);
                  setRejectionReason('');
                  setSendToHR(false);
                }}
                variant="outlined"
                className="btn btn-pink-empty"
                sx={{
                  borderColor: '#e91e63',
                  color: '#e91e63',
                  px: 4,
                  py: 1.5,
                  borderRadius: '4px',
                  textTransform: 'none',
                  minWidth: '100px',
                  '&:hover': { 
                    borderColor: '#c2185b',
                    backgroundColor: 'rgba(233, 30, 99, 0.04)'
                  }
                }}
              >
                Cancel
              </Button>
            </Box>
          </Box>
        </Box>
      </Dialog>
    </Box>
  );
};

export default ReportsPage;