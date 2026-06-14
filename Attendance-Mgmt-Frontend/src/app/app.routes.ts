import { Routes } from '@angular/router';

import { PublicLayoutComponent } from './Layout/public-layout/public-layout.component';
import { MainLayoutComponent } from './Layout/main-layout/main-layout.component';
import { AuthGuard } from './Core/Guards/auth-guard';
import { RoleGuard } from './Core/Guards/role-guard';
import { UserRole } from './Features/Auth/Service/loginservice';
import { LoginGuard } from './Core/Guards/login-guard';
import { LeaveRequestComponent } from './Features/Manager-Features/leave-request/leave-request.component';
import { LeavebalanceComponent } from './Features/Manager-Features/leavebalance/leavebalance.component';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'auth/login',
    pathMatch: 'full',
  },
  {
    path: 'auth',
    component: PublicLayoutComponent,
    children: [
      {
        path: 'login',
        title: 'Attendance | Login',
        canActivate: [LoginGuard],
        loadComponent: () =>
          import('./Features/Auth/login/login.component')
            .then((m) => m.LoginComponent),
      },
    ],
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [AuthGuard],
    children: [
      {
        path: 'manager',
        canActivate: [RoleGuard],
        data: { roles: [UserRole.Manager] },
        children: [
          {
            path: 'dashboard',
            title: 'Manager | Dashboard',
            loadComponent: () =>
              import('./Features/Manager-Features/manager-dashboard/manager-dashboard.component')
                .then((m) => m.ManagerDashboardComponent),
          },
          {
            path: 'employee-management',
            title: 'Manager | Employee Management',
            children: [
              {
                path: 'employees',
                title: 'Manager | Employees',
                loadComponent: () =>
                  import('./Features/Manager-Features/employees/employees.component')
                    .then((m) => m.EmployeesComponent),
              },
              {
                path: 'attendancedetail/:id',
                title: 'Manager | Attendance Detail',
                loadComponent: () =>
                  import('./Features/Manager-Features/attendance-details/attendance-details.component')
                    .then((m) => m.AttendanceDetailsComponent),
              }
            ]
          },
          {
            path: 'publicholiday',
            title: 'Manager | Public Holidays',
            loadComponent: () =>
              import('./Features/Manager-Features/public-holiday/public-holiday.component')
                .then((m) => m.PublicHolidayComponent)
          },
          {
            path: 'leaverequest',
            title: 'Manager | Leave Requests',
            loadComponent: () =>
              import('./Features/Manager-Features/leave-request/leave-request.component')
                .then((m) => LeaveRequestComponent)
          },
          {
            path: 'leavebalance',
            title : 'Manager | Leave Balance ',
            loadComponent: () =>
              import('./Features/Manager-Features/leavebalance/leavebalance.component')
            .then((m)=>LeavebalanceComponent)
          },
          {
            path:'allregularizedrequests',
            title: 'Manager | Regularized Requests',
            loadComponent : () =>
              import('./Features/Manager-Features/attendance-regularize/attendance-regularize.component')
              .then((m)=>m.AttendanceRegularizeComponent)
          }
        ],
      },
      {
        path: 'employee',
        canActivate: [RoleGuard],
        data: { roles: [UserRole.Employee] },
        children: [
          {
            path: '',
            redirectTo: 'dashboard',
            pathMatch: 'full',
            title: 'Employee | Redirect'
          },
          {
            path: 'dashboard',
            title: 'Employee | Dashboard',
            loadComponent: () =>
              import('./Features/Employee-Features/employee-dashboard/employee-dashboard.component')
                .then((m) => m.EmployeeDashboardComponent),
          },
          {
            path: 'attendance',
            title: 'Employee | Attendance',
            loadComponent: () =>
              import('./Features/Employee-Features/attendance/attendance.component')
                .then((m) => m.AttendanceComponent),
          },
          {
            path: 'leaves',
            title: 'Employee | Leaves',
            loadComponent: () =>
              import('./Features/Employee-Features/leave/leave.component')
                .then((m) => m.LeaveComponent),
          },
          {
            path: 'leavebalance',
            title: 'Employee | LeaveBalance',
            loadComponent: () =>
              import('./Features/Employee-Features/leave-balance/leave-balance.component')
                .then((m) => m.LeaveBalanceComponent),
          },
          {
            path: 'regularizedrequests',
            title : 'Employee | Regularized Requests',
            loadComponent : ()=>
              import('./Features/Employee-Features/attendance-regularize-request/attendance-regularize-request.component')
              .then((m)=>m.AttendanceRegularizeRequestComponent),
          }
        ],
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'auth/login',
  },

];