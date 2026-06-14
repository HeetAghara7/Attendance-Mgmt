import { Component } from '@angular/core';
import { LeaveRequest, ManagerDashboardservice } from '../Service/manager-dashboardservice';
import { Toasterservice } from '../../../../Core/Service/toaster-service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { APP_ROUTES } from '../../../../Constant/ConstAppRoutes';
import { SignalrService } from '../../../../Core/Service/signalr-service';
import { NOTIFICATION } from '../../../../Constant/OtherConst';

@Component({
  selector: 'app-pendingleave',
  imports: [CommonModule],
  templateUrl: './pendingleave.component.html',
  styleUrl: './pendingleave.component.css',
})
export class PendingleaveComponent {
  pendingLeaves : LeaveRequest [] =[];
  constructor(private dashboardService : ManagerDashboardservice , 
          private toasterservice : Toasterservice, 
          private router: Router,
          private signalrService : SignalrService) {}

  ngOnInit(): void {
    this.loadleave();
    this.signalrService.leaveNotification$
    .subscribe((data) => {
      if(data.type == NOTIFICATION.Manager){
        this.loadleave();
      }
    });
  }
  loadleave()
  {
    this.dashboardService.getPendingLeave().subscribe({
      next : (res) => {
        if(!res.data) return;
        this.pendingLeaves = res.data;
      },
      error : (err) =>{
        this.toasterservice.error(err.error.message);
      }
    })
  }
  viewall(){
    this.router.navigate([APP_ROUTES.MANAGER_LEAVEREQUEST]);
  }
}
