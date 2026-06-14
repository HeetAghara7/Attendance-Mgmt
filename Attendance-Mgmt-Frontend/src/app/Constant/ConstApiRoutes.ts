import { NOTIFICATION } from "./OtherConst";

export const API_ROUTES = {

    AUTH: {
      LOGIN: '/auth/login'
    },
  
    USER: {
      GET_PROFILE: '/user/getprofile',
      GET_USER_GRID: '/user/getusergrid',
      ADD_EMPLOYEE : '/user/create',
      DELETE_EMPLOYEE: (id: number) => `/user/deleteemployee/${id}`
    },
  
    ATTENDANCE: {
      GET_ATTENDANCE: '/attendance/getattendance',
      FILL_ATTENDANCE: '/attendance/fillattendance',
      MANAGER_ATTENDANCEDETAIL :'/attendance/getattendancegrid',
      APPLY_ATTENDANCE_REGULARIZE: '/attendanceregularize/applyregularize',
      EMPLOYEE_ATTENDANCE_REGULARIZE:'/attendanceregularize/getemployeeattendanceregularizegrid',
      MANAGER_ATTENDANCE_REGULARIZE:'/attendanceregularize/getallregularizerequest',
      CANCEL_REGULARIZE_REQUEST :(id:number)=> `/attendanceregularize/cancelregularizerequest/${id}`,
      REJECT_REGULARIZE_REQUEST : '/attendanceregularize/rejectregularizerequest',
      APPROVE_REGULARIZE_REQUEST : '/attendanceregularize/approveregularizerequest'
    },

    PUBLIC_HOLIDAY:{
      GET_HOLIDAY:'/publicholiday/getholiday',
      ADD_HOLIDAY :'/publicholiday/addholiday',
      DELETE_HOLIDAY:'/publicholiday/removeholiday'
    },
    LEAVE : {
      LEAVE_REQUEST : '/leave/leaverequest',
      LEAVE_GRID : '/leave/getleavegrid',
      MANAGER_LEAVE_GRID :'/leave/getmanagerleaverequest',
      LEAVE_REQUEST_REJECT : '/leave/rejectleaverequest',
      LEAVE_REQUEST_APPROVE : '/leave/approveleaverequest',
      CANCEL_LEAVE_REQUEST :(id :number) => `/leave/leaveCancel/${id}`,
    },

    LEAVEBALANCE : {
      EMPLOYEE : '/leaveBalance/getemployee',
      GETLEAVEBALANCE : '/leaveBalance/employeeleavebalance',
      LEAVEBALANCE : '/leaveBalance/getleavebalance',
      EXPORTCSV:'/reportgeneration/generate-report'
    },
    DASHBOARD : {
      STATEDATA : '/employeedashboard/getsummarydata',
      UPCOMINGHOLIDAY: '/employeedashboard/getUpcomingholiday',
      PIEDATA : '/employeedashboard/getpichartdata',
      MANAGER_WEEKLYATTENDANCE : '/managerdashboard/getweeklyattendance',
      MANAGER_PENDINGLEAVE : '/managerdashboard/getpendingleave',
      MANAGER_HIGHESTLEAVE : '/managerdashboard/gethighestleave'
    },
    SIGNALR : {
      NOTIFICATION :'http://localhost:5177/notificationHub' 
    }
  
  };
  export const COOKIE_KEYS = {
    ACCESS_TOKEN: 'access_token'
  };
