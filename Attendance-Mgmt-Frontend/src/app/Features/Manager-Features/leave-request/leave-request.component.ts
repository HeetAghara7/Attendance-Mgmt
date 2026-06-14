import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import { DataTableComponent, TableColumn } from '../../../Reusable/data-table/data-table.component';
import {
  LeaveFilter,
  LeaveRequest,
  LeaveRequestservice,
  LeaveStatus,
} from './Service/leave-requestservice';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { FilterPanelComponent } from '../../../Reusable/filter-panel/filter-panel.component';
import { FilterType, NOTIFICATION } from '../../../Constant/OtherConst';
import { DateFilterOptions, LeaveStatusOptions } from '../../../Models/Filter-Model';
import { FilterField } from '../../../Models/Filter-models';
import { LeaveActionDialogComponent } from '../../../Shared/Dialog-Box/leave-action-dialog/leave-action-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import { PageEvent } from '../../Employee-Features/leave/service/leaveservice';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';
import { SignalrService } from '../../../Core/Service/signalr-service';

@Component({
  selector: 'app-leave-request',
  standalone: true,
  imports: [DataTableComponent, CommonModule, FilterPanelComponent],
  templateUrl: './leave-request.component.html',
  styleUrl: './leave-request.component.css',
})
export class LeaveRequestComponent implements OnInit {
  LeaveStatus = LeaveStatus;
  leaves: LeaveRequest[] = [];
  total = 0;
  selectedMonth: number | null = null;
  selectedYear: number | null = null;
  pageSize = 10;
  status: LeaveStatusOptions | null = null;
  pageIndex = 0;
  isFilterOpen = false;
  loading = false;
  activeFilters: string[] = [];
  showAction = true;
  columns: TableColumn[] = [
    { key: 'name', label: 'Employee Name' },
    { key: 'reason', label: 'Reason' },
    { key: 'startDate', label: 'Start Date' },
    { key: 'endDate', label: 'End Date' },
    { key: 'totalDay', label: 'Days' },
    { key: 'leaveType', label: 'Type' },
    { key: 'leaveStatus', label: 'Status' },
  ];
  filterConfig: FilterField[] = [
    {
      key: 'month',
      label: 'Month',
      type: FilterType.SELECT,
      options: DateFilterOptions.MONTHS,
    },
    {
      key: 'year',
      label: 'Year',
      type: FilterType.SELECT,
      options: DateFilterOptions.getYears(),
    },
    {
      key: 'status',
      label: 'Status',
      type: FilterType.SELECT,
      options: LeaveStatusOptions.STATUS,
    },
  ];
  searchSubject = new Subject<string>();
  searchText: string = '';
  constructor(
    private leaveService: LeaveRequestservice,
    private toasterservice: Toasterservice,
    private dialog: MatDialog,
    private toasterService: Toasterservice,
    private signalrService: SignalrService
  ) {}

  ngOnInit(): void {
    this.initSearch();
    this.loadLeaves();
    this.signalrService.leaveNotification$
    .subscribe((data) => {
      if(data.type == NOTIFICATION.Manager){
        this.loadLeaves();
      }
    });
  }

  loadLeaves(event?: PageEvent): void {
    if (event) {
      this.pageIndex = event.pageIndex ?? this.pageIndex;
      this.pageSize = event.pageSize ?? this.pageSize;
    }
    this.loading = true;
    const payload = {
      pageNumber: (event?.pageIndex ?? this.pageIndex ?? 0) + 1,
      pageSize: event?.pageSize ?? this.pageSize,
      month: this.selectedMonth ? this.selectedMonth : undefined,
      year: this.selectedYear ? this.selectedYear : undefined,
      status: this.status,
      search: this.searchText?.trim() || undefined
    };
    this.leaveService.getLeaveRequests(payload).subscribe({
      next: (res) => {
        if (res.data) {
          this.leaves = res.data.data;
          this.total = res.data.totalRecored;
        }
        this.loading = false;
        this.showAction =
          this.leaves.length > 0 && this.leaves[0]?.leaveStatus == LeaveStatus.Pending;
      },
      error: (err) => {
        this.toasterservice.error(err.error.message);
      },
    });
  }

  handleAction(event: { action: string; row: number }): void {
    if (event.action === 'Accept') {
      this.openLeaveActionDialog(event.row, 'approve');
    }

    if (event.action === 'Reject') {
      this.openLeaveActionDialog(event.row, 'reject');
    }
  }
  openFilter() {
    this.isFilterOpen = true;
  }
  closeFilter() {
    this.isFilterOpen = false;
  }
  onFilter(value: LeaveFilter) {
    if (value?.month) {
      this.selectedMonth = value.month;
    }
    if (value?.year) {
      this.selectedYear = value.year;
    }
    this.status = value.status ?? null;

    this.loadLeaves();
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
        this.leaveService.approveLeaveRequest(payload).subscribe({
          next: (res) => {
            this.toasterService.success(res.message);
            this.loadLeaves();
          },
        });
      } else {
        this.leaveService.rejectLeaveRequest(payload).subscribe({
          next: (res) => {
            this.toasterService.success(res.message);
            this.loadLeaves();
          },
        });
      }
    });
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
      this.loadLeaves();
    });
  }
}
