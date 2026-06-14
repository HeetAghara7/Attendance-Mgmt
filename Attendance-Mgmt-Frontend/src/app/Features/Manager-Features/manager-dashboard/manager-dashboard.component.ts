import { Component } from '@angular/core';
import { AttendanceChartComponent } from './attendance-chart/attendance-chart.component';
import { HighestLeaveComponent } from './highest-leave/highest-leave.component';
import { PendingleaveComponent } from './pendingleave/pendingleave.component';
import { UpcomingholidayComponent } from '../../Employee-Features/employee-dashboard/upcomingholiday/upcomingholiday.component';

@Component({
  selector: 'app-manager-dashboard',
  imports: [AttendanceChartComponent,HighestLeaveComponent,PendingleaveComponent,UpcomingholidayComponent],
  templateUrl: './manager-dashboard.component.html',
  styleUrl: './manager-dashboard.component.css',
})
export class ManagerDashboardComponent {

}
