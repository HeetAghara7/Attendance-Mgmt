import { Component } from '@angular/core';
import { DataTableComponent } from '../../../Reusable/data-table/data-table.component';
import { FilterPanelComponent } from '../../../Reusable/filter-panel/filter-panel.component';
import { FilterField } from '../../../Models/Filter-models';
import { FilterType, NOTIFICATION, swalConfig } from '../../../Constant/OtherConst';
import { LeaveStatusOptions } from '../../../Models/Filter-Model';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { AttendaceRegularizeGridDto, AttendaceregularizeService, AttendanceRegularizeGridRequest } from './service/attendaceregularizeservice';
import { PageEvent } from '../leave/service/leaveservice';
import { LeaveStatus } from '../../Manager-Features/leave-request/Service/leave-requestservice';
import Swal from 'sweetalert2';
import { SignalrService } from '../../../Core/Service/signalr-service';

@Component({
  selector: 'app-attendance-regularize-request',
  imports: [DataTableComponent, FilterPanelComponent ,CommonModule,ReactiveFormsModule],
  templateUrl: './attendance-regularize-request.component.html',
  styleUrl: './attendance-regularize-request.component.css',
})
export class AttendanceRegularizeRequestComponent {
  filterConfig: FilterField[] = [
    {
      key: 'status',
      label: 'Status',
      type: FilterType.SELECT,
      options: LeaveStatusOptions.STATUS,
    },
  ];

  isFilterOpen = false;
  attendanceRegularizations: AttendaceRegularizeGridDto[] = [];
  activeFilters: string[] = [];
  pageIndex = 0;
  pageSize = 10;
  total = 0;
  request: AttendanceRegularizeGridRequest = {
    pageNumber: 1,
    pageSize: 10,
    status: null
  };

  columns = [
    {key: 'id',label: 'Id'},
    {key: 'reason',label: 'Reason'},
    {key: 'date',label: 'Date'},
    {key: 'currentStatus',label: 'Current Status'},
    {key: 'requestedStatus',label: 'Requested Status'},
    {key: 'cuurentType',label: 'Current Type'},
    {key: 'requestedType',label: 'Requested Type'},
    {key:'status',label: 'Status'}
  ];
  showaction =false;

  constructor(
    private attendanceService : AttendaceregularizeService, 
    private toasterService : Toasterservice,
    private signalrService: SignalrService
  ){}
  ngOnInit()  {
   this.loadAttendanceRegularizations();
   this.signalrService.employeeNotification$
    .subscribe((data) => {
      if(data.type == NOTIFICATION.ActiononRegularize){
        this.loadAttendanceRegularizations();
      }
    });
  }
  loadAttendanceRegularizations(event?: PageEvent): void {

    if (event) {
      this.pageIndex = event.pageIndex;
      this.pageSize = event.pageSize;
  
      this.request.pageNumber = event.pageIndex + 1;
      this.request.pageSize = event.pageSize;
    }
  
    this.attendanceService
    .getAttendanceRegularizations(this.request)
    .subscribe({
      next: (response) => {
        if(response.data){
          this.attendanceRegularizations = response.data.data;
          this.total = response.data.record;
          this.showaction =
          this.attendanceRegularizations.length > 0 &&
          this.attendanceRegularizations.some(
            request => request.status === LeaveStatus.Pending
          ); 
        }
      },
      error : (err) =>{
          this.toasterService.error(err.error.message);
      }
    });
  }
  onFilter(status: string): void {
    this.request.status =
      status === '' ? null : Number(status);
    this.request.pageNumber = 1;
    this.pageIndex = 0;
    this.loadAttendanceRegularizations();
  }
  closeFilter(): void {
    this.isFilterOpen = false;
  }
  handleAction(event: { action: string; row: number }): void{
    Swal.fire({
      title: swalConfig.title,
      text: swalConfig.text,
      icon: swalConfig.icon,
      showCancelButton: true,
      confirmButtonColor: swalConfig.confirmButtonColor,
      cancelButtonColor: swalConfig.cancelButtonColor,
      confirmButtonText: swalConfig.cancelconfirmbuttton,
      cancelButtonText: swalConfig.cancelButtonText,
    }).then((result) => {
      if (result.isConfirmed) {
        this.attendanceService.cancelRegularizeRequest(event.row).subscribe({
          next: (res) => {
            this.loadAttendanceRegularizations();
            this.toasterService.success(res.message);
          },
          error: (err) => {
            this.toasterService.error(err.error.message);
          },
        });
      }
    });
  }
}
