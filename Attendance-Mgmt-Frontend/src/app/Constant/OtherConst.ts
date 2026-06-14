export const ToasterPosition ='toast-top-right'
export const AuthorizationTokenNAme = 'Bearer'
export enum SortingDirection {
    ASC = 'asc',
    DESC = 'desc'
  }
export const DefaultNameWord ='U'
export enum FilterType {
    TEXT = 'text',
    SELECT = 'select',
    DATE = 'date',
    DATERANGE = 'daterange',
    TOGGLE = 'toggle'
  }
export const swalConfig = {
    title: 'Are you sure?',
    text: 'You will not be able to recover this',
    icon: 'warning' as const,
    showCancelButton: true,
    confirmButtonColor: '#DC2626',
    cancelButtonColor: '#534AB7',
    confirmButtonText: 'Yes, delete it!',
    cancelButtonText: 'Cancel',
    cancelconfirmbuttton:'Yes , cancel it!' 
  };
  export const enum LeaveType {
    FullDay = 1,
    FirstHalf = 2,
    SecondHalf = 3,
  }
  export const LEAVE_TYPE_OPTIONS = [
    {
      label: 'Full Day',
      value: LeaveType.FullDay,
    },
    {
      label: 'First Half',
      value: LeaveType.FirstHalf,
    },
    {
      label: 'Second Half',
      value: LeaveType.SecondHalf,
    },
  ];
  export const NOTIFICATION = {
    Manager : 'NEW_LEAVE_REQUEST',
    LeaveAction : 'LEAVE_STATUS',
    ManagerNotification:'ReceiveLeaveEvent',
    EmployeeNotification:'ReceiveEmployeeNotification',
    NewRegularizeRequest:'New_Regularize',
    ActiononRegularize : 'Regularization_action'
  }
  export const DOWNLOADED='CSV exported successfully';
