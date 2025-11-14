// App.js or Routes configuration example
import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider } from './contexts/AuthContext';
import SystemRouteGuard from './components/SystemRouteGuard';

// Import your pages
import ZainLoginScreen from './pages/login';
import ZainDashboard from './pages/dashboard';

// Import system-specific pages
import SkillGapPage from './pages/SkillGap';
// import ZainUmrahPage from './pages/systems/ZainUmrahPage';
// import NurseryRequestsPage from './pages/systems/NurseryRequestsPage';
// import CoachingProgramPage from './pages/systems/CoachingProgramPage';
// import ZainLearningPage from './pages/systems/ZainLearningPage';
// import HandsetRequestsPage from './pages/systems/HandsetRequestsPage';
// import DocumentumPage from './pages/systems/DocumentumPage';
// import ZainiacPage from './pages/systems/ZainiacPage';
// import ZainFlowPage from './pages/systems/ZainFlowPage';
// import BPMPage from './pages/systems/BPMPage';

// System IDs mapping (based on your API response)
const SYSTEM_IDS = {
  SKILL_GAP: 6,
  ZAIN_UMRAH: 11,
  NURSERY: 3, // Example IDs - adjust based on your actual system IDs
  COACHING: 16,
  LEARNING: 5,
  HANDSET: 7,
  DOCUMENTUM: 8,
  ZAINIAC: 9,
  ZAINFLOW: 10,
  BPM: 12,
};

function App() {
  return (
    <AuthProvider>
      <Router basename='/EmployeePortal'>
        <Routes>
          {/* Public Routes */}
          <Route path="/" element={<ZainLoginScreen />} />
          
          {/* Protected Dashboard */}
          <Route 
            path="/dashboard" 
            element={
              <SystemRouteGuard>
                <ZainDashboard />
              </SystemRouteGuard>
            } 
          />

          {/* System-Specific Protected Routes */}
          
          {/* Skill Gap System */}
          <Route 
            path="/skill-gap/*" 
            element={
              <SystemRouteGuard requiredSystemId={SYSTEM_IDS.SKILL_GAP}>
                <SkillGapPage />
              </SystemRouteGuard>
            } 
          />

       

          {/* Default redirects */}
          <Route path="/" element={<Navigate to="/dashboard" replace />} />
          <Route path="*" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </Router>
    </AuthProvider>
  );
}

export default App;

