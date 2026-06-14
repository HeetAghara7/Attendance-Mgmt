import { Component } from '@angular/core';
import { HighestLeaveEmployeeResponse, ManagerDashboardservice } from '../Service/manager-dashboardservice';
import { Toasterservice } from '../../../../Core/Service/toaster-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-highest-leave',
  imports: [CommonModule],
  templateUrl: './highest-leave.component.html',
  styleUrl: './highest-leave.component.css',
})
export class HighestLeaveComponent {
  leaveList : HighestLeaveEmployeeResponse[] =[];

  constructor(private dashboardService : ManagerDashboardservice , private toasterService : Toasterservice){}
  
  ngOnInit(){
    this.loadleave();
  }

  loadleave()
  {
    this.dashboardService.getHighestLeave()
      .subscribe({
        next : (res) => {
          if(!res.data) return;
          this.leaveList = res.data;
        },
        error : (err)=> {
          this.toasterService.error(err.error.message);
        }
      })
  }
  getInitials(name: string): string {
    return name.split(' ').map(n => n[0]).join('').toUpperCase();
  }
  
}
