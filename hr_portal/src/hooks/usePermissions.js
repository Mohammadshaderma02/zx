// hooks/usePermissions.js
import { useAuth } from '../contexts/AuthContext';

/**
 * Custom hook for permission management
 * Provides easy-to-use permission checking functions
 */
export const usePermissions = () => {
  const { user, hasPermission, hasAnyPermission, hasAllPermissions, getUserPermissions } = useAuth();

  // Common permission constants
  const PERMISSIONS = {
    // Employee Management
    EMPLOYEE_VIEW: 'EMPLOYEE_VIEW',
    EMPLOYEE_CREATE: 'EMPLOYEE_CREATE',
    EMPLOYEE_EDIT: 'EMPLOYEE_EDIT',
    EMPLOYEE_DELETE: 'EMPLOYEE_DELETE',
    EMPLOYEE_MANAGEMENT: 'EMPLOYEE_MANAGEMENT',
    
    // Leave Management
    LEAVE_VIEW_OWN: 'LEAVE_VIEW_OWN',
    LEAVE_CREATE: 'LEAVE_CREATE',
    LEAVE_VIEW_ALL: 'LEAVE_VIEW_ALL',
    LEAVE_APPROVE: 'LEAVE_APPROVE',
    LEAVE_MANAGEMENT: 'LEAVE_MANAGEMENT',
    
    // Reports
    VIEW_REPORTS: 'VIEW_REPORTS',
    GENERATE_REPORTS: 'GENERATE_REPORTS',
    EXPORT_REPORTS: 'EXPORT_REPORTS',
    
    // Administration
    ADMIN_ACCESS: 'ADMIN_ACCESS',
    USER_MANAGEMENT: 'USER_MANAGEMENT',
    PERMISSION_MANAGEMENT: 'PERMISSION_MANAGEMENT',
    SYSTEM_SETTINGS: 'SYSTEM_SETTINGS',
    
    // HR Specific
    HR_VIEW_SALARY: 'HR_VIEW_SALARY',
    HR_EDIT_SALARY: 'HR_EDIT_SALARY',
    HR_VIEW_PERFORMANCE: 'HR_VIEW_PERFORMANCE',
    HR_RECRUITMENT: 'HR_RECRUITMENT',
  };

  // Helper functions for specific permission scenarios
  const canViewEmployees = () => {
    return hasAnyPermission([
      PERMISSIONS.EMPLOYEE_VIEW,
      PERMISSIONS.EMPLOYEE_MANAGEMENT,
      PERMISSIONS.HR_VIEW_PERFORMANCE
    ]);
  };

  const canEditEmployees = () => {
    return hasAnyPermission([
      PERMISSIONS.EMPLOYEE_EDIT,
      PERMISSIONS.EMPLOYEE_MANAGEMENT
    ]);
  };

  const canManageLeaves = () => {
    return hasAnyPermission([
      PERMISSIONS.LEAVE_APPROVE,
      PERMISSIONS.LEAVE_MANAGEMENT,
      PERMISSIONS.LEAVE_VIEW_ALL
    ]);
  };

  const canViewReports = () => {
    return hasAnyPermission([
      PERMISSIONS.VIEW_REPORTS,
      PERMISSIONS.GENERATE_REPORTS
    ]);
  };

  const isAdmin = () => {
    return hasPermission(PERMISSIONS.ADMIN_ACCESS);
  };

  const isHR = () => {
    return hasAnyPermission([
      PERMISSIONS.HR_VIEW_SALARY,
      PERMISSIONS.HR_RECRUITMENT,
      PERMISSIONS.EMPLOYEE_MANAGEMENT
    ]);
  };

  const isManager = () => {
    return hasAnyPermission([
      PERMISSIONS.LEAVE_APPROVE,
      PERMISSIONS.EMPLOYEE_MANAGEMENT,
      PERMISSIONS.VIEW_REPORTS
    ]);
  };

  // Get user role based on permissions
  const getUserRole = () => {
    if (isAdmin()) return 'Admin';
    if (isHR()) return 'HR';
    if (isManager()) return 'Manager';
    return 'Employee';
  };

  // Check if user has any management permissions
  const hasManagementAccess = () => {
    return hasAnyPermission([
      PERMISSIONS.EMPLOYEE_MANAGEMENT,
      PERMISSIONS.LEAVE_MANAGEMENT,
      PERMISSIONS.ADMIN_ACCESS,
      PERMISSIONS.USER_MANAGEMENT
    ]);
  };

  // Filter menu items based on permissions
  const getAvailableMenuItems = () => {
    const menuItems = [
      {
        id: 'profile',
        title: 'My Profile',
        path: '/profile',
        icon: 'AccountCircle',
        permission: null, // Everyone has access
      },
      {
        id: 'employees',
        title: 'Employee Management',
        path: '/employees',
        icon: 'People',
        permission: [PERMISSIONS.EMPLOYEE_MANAGEMENT, PERMISSIONS.EMPLOYEE_VIEW],
      },
      {
        id: 'leaves',
        title: 'Leave Management',
        path: '/leave-requests',
        icon: 'Assignment',
        permission: [PERMISSIONS.LEAVE_MANAGEMENT, PERMISSIONS.LEAVE_VIEW_OWN],
      },
      {
        id: 'reports',
        title: 'Reports',
        path: '/reports',
        icon: 'Assessment',
        permission: [PERMISSIONS.VIEW_REPORTS],
      },
      {
        id: 'settings',
        title: 'Settings',
        path: '/settings',
        icon: 'Settings',
        permission: [PERMISSIONS.ADMIN_ACCESS],
      },
    ];

    return menuItems.filter(item => {
      if (!item.permission) return true; // No permission required
      if (Array.isArray(item.permission)) {
        return hasAnyPermission(item.permission);
      }
      return hasPermission(item.permission);
    });
  };

  return {
    // Permission constants
    PERMISSIONS,
    
    // Basic permission functions from auth context
    hasPermission,
    hasAnyPermission,
    hasAllPermissions,
    getUserPermissions,
    
    // Convenience functions
    canViewEmployees,
    canEditEmployees,
    canManageLeaves,
    canViewReports,
    
    // Role checking
    isAdmin,
    isHR,
    isManager,
    getUserRole,
    hasManagementAccess,
    
    // UI helpers
    getAvailableMenuItems,
    
    // User info
    user,
  };
};