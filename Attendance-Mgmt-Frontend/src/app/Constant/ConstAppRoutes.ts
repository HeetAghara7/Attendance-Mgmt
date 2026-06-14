import { E } from "@angular/cdk/keycodes";

export const APP_ROUTES = {
    LOGIN: '/auth/login',
  
    MANAGER_DASHBOARD: '/manager/dashboard',
    MANAGER_EMPLOYEES: '/manager/employee-management/employees',
    MANAGER_PUBLICHOLIDAY: '/manager/publicholiday',
    MANAGER_LEAVEREQUEST : '/manager/leaverequest',
    MANAGER_ATTENDANCE_DETAIL: '/manager/employee-management/attendancedetail',
    MANAGER_LEAVEBALANCE:'/manager/leavebalance',
    
    EMPLOYEE_DASHBOARD: '/employee/dashboard',
    EMPLOYEE_ATTENDANCE: '/employee/attendance',
    EMPLOYEE_LEAVEBALANCE:'/employee/leavebalance',
    LEAVE : '/employee/leaves',

    ATTENDANCEREGULARIZED : '/employee/regularizedrequests',
    ALLATTENDANCEREGULARIZED:'/manager/allregularizedrequests'
  };
