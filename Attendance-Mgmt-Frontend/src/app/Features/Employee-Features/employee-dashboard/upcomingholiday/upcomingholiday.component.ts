import { Component } from '@angular/core';
import { DashboardService, EmployeeDashboardHolidayResponse } from '../service/dashboard-service';
import { ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Toasterservice } from '../../../../Core/Service/toaster-service';

@Component({
  selector: 'app-upcomingholiday',
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './upcomingholiday.component.html',
  styleUrl: './upcomingholiday.component.css',
})
export class UpcomingholidayComponent {
  holidays:
  EmployeeDashboardHolidayResponse[] = [];

constructor(private dashboardService: DashboardService,
  private toasterservice : Toasterservice
) { }

ngOnInit(): void {
  this.loadHoliday();
}

loadHoliday() {
  this.dashboardService
    .getHolidayData()
    .subscribe({
      next: (res) => {
        if (res.data) {
          this.holidays = res.data;
        }
      },
      error :(err)=>{
        this.toasterservice.error(err.error.message);
      }
    });
}
}
