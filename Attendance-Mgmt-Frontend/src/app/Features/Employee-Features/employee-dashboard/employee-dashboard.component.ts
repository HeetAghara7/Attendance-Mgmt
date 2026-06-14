import { Component } from '@angular/core';
import { StateDataComponent } from './state-data/state-data.component';
import { UpcomingholidayComponent } from './upcomingholiday/upcomingholiday.component';
import { PiechartComponent } from './piechart/piechart.component';
@Component({
  selector: 'app-employee-dashboard',
  imports: [PiechartComponent,UpcomingholidayComponent,StateDataComponent],
  templateUrl: './employee-dashboard.component.html',
  styleUrl: './employee-dashboard.component.css',
})
export class EmployeeDashboardComponent {

}
