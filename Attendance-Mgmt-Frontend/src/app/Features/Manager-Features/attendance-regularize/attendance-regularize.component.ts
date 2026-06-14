import { Component } from '@angular/core';
import { DataTableComponent } from '../../../Reusable/data-table/data-table.component';
import { FilterPanelComponent } from '../../../Reusable/filter-panel/filter-panel.component';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { FilterType, NOTIFICATION } from '../../../Constant/OtherConst';
import { FilterField, LeaveStatus } from '../../../Models/Filter-models';
import { LeaveStatusOptions } from '../../../Models/Filter-Model';
import { AttendaceRegularizeGridDto, AttendanceRegularizeGridRequest } from '../../Employee-Features/attendance-regularize-request/service/attendaceregularizeservice';
import { RegularizeRequestService } from './service/regularize-request-service';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { PageEvent } from '../../Employee-Features/leave/service/leaveservice';
import { LeaveActionDialogComponent } from '../../../Shared/Dialog-Box/leave-action-dialog/leave-action-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import { SignalrService } from '../../../Core/Service/signalr-service';

@Component({
  selector: 'app-attendance-regularize',
  imports: [DataTableComponent,FilterPanelComponent,CommonModule,ReactiveFormsModule],
  templateUrl: './attendance-regularize.component.html',
  styleUrl: './attendance-regularize.component.css',
})
export class AttendanceRegularizeComponent {
  columns = [
    {key: 'id',label: 'Id'},
    {key: 'name',label:'Employee'},
    {key: 'reason',label:'Reason'},
    {key: 'date',label:'Date'},
    {key: 'currentStatus',label: 'Current Status'},
    {key: 'requestedStatus',label: 'Requested Status'},
    {key: 'cuurentType',label: 'Current Type'},
    {key: 'requestedType',label: 'Requested Type'},
    {key:'status',label: 'Status'}
  ];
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
    status: null,
    search: ''
  };
  searchText:string = '';
  searchSubject = new Subject<string>();
  showaction = false;

  constructor(
    private regularizedservice:RegularizeRequestService,
    private toasterService : Toasterservice,
    private dialog : MatDialog,
    private signalrService: SignalrService
  ){}
  ngOnInit() {
    this.initSearch();
    this.loadRegularizedRequest();
    this.signalrService.leaveNotification$
    .subscribe((data) => {
      if(data.type == NOTIFICATION.NewRegularizeRequest){
        this.loadRegularizedRequest();
      }
    });
    
  }
  loadRegularizedRequest(event?: PageEvent)
  {
    if (event) {
      this.pageIndex = event.pageIndex;
      this.pageSize = event.pageSize;
  
      this.request.pageNumber = event.pageIndex + 1;
      this.request.pageSize = event.pageSize;
     
    }
    this.request.search = this.searchText;
  
    this.regularizedservice
    .getAllRegularizedRequests(this.request)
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
    this.loadRegularizedRequest();
  }
  closeFilter(): void {
    this.isFilterOpen = false;
  }
  onSearch(value: string): void {
    this.searchSubject.next(value);
  }
  private initSearch(): void {
    this.searchSubject.pipe(
      debounceTime(600),
      distinctUntilChanged()
    ).subscribe((term) => {
      this.searchText = term;
      this.pageIndex = 0; 
      this.loadRegularizedRequest();
    });
  }
  handleAction(event: { action: string; row: number }): void {
    if (event.action === 'Approve') {
      this.openLeaveActionDialog(event.row, 'approve');
    }
  
    if (event.action === 'Reject') {
      this.openLeaveActionDialog(event.row, 'reject');
    }
  }
  openLeaveActionDialog(id: number, action: string): void {
    const dialogRef = this.dialog.open(LeaveActionDialogComponent, {
      width: '450px',
      disableClose: true,
      data: {
        id,
        action,
      },
    });
    dialogRef.afterClosed().subscribe((result) => {
      if (!result) return;
      const payload = {
        id: result.id,
        managerComment: result.managerComment,
      };
      if (result.action === 'approve') {
        this.regularizedservice.approveRegularizeRequest(payload).subscribe({
          next: (res) => {
            this.toasterService.success(res.message);
            this.loadRegularizedRequest();
          },
        });
      } else {
        this.regularizedservice.rejectRegularizeRequest(payload).subscribe({
          next: (res) => {
            this.toasterService.success(res.message);
            this.loadRegularizedRequest();
          },
        });
      }
    });
  }
}
