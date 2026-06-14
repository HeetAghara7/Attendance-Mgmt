import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { LeaveRequest, LeaveResponseItem, Leaveservice, PageEvent } from './service/leaveservice';
import { LeaveDialogComponent } from '../../../Shared/Dialog-Box/leave-dialog/leave-dialog.component';
import { DataTableComponent } from '../../../Reusable/data-table/data-table.component';
import { FilterPanelComponent } from '../../../Reusable/filter-panel/filter-panel.component';
import { CommonModule } from '@angular/common';
import { FilterField, LeaveStatus } from '../../../Models/Filter-models';
import { FilterType, NOTIFICATION, swalConfig } from '../../../Constant/OtherConst';
import { DateFilterOptions, LeaveStatusOptions } from '../../../Models/Filter-Model';
import { FormsModule } from '@angular/forms';
import Swal from 'sweetalert2';
import { LeaveFilter } from '../../Manager-Features/leave-request/Service/leave-requestservice';
import { SignalrService } from '../../../Core/Service/signalr-service';
@Component({
  selector: 'app-leave',
  imports: [DataTableComponent, FilterPanelComponent, CommonModule, FormsModule],
  templateUrl: './leave.component.html',
  styleUrl: './leave.component.css',
})
export class LeaveComponent implements OnInit {
  leaves: LeaveResponseItem[] = [];
  showaction = false;
  total: number = 0;
  isFilterOpen = false;
  pageSize = 10;
  selectedMonth: number | null = null;
  selectedYear: number | null = null;
  pageIndex = 0;
  status: LeaveStatusOptions | null = null;
  activeFilters: string[] = [];
  columns = [
    { key: 'id', label: 'Id' },
    { key: 'startDate', label: 'Start Date' },
    { key: 'endDate', label: 'End Date' },
    { key: 'totalDays', label: 'Days' },
    { key: 'type', label: 'Leave Type' },
    { key: 'status', label: 'Status' },
    { key: 'reason', label: 'Reason' },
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

  constructor(
    private toastersevice: Toasterservice,
    private dialog: MatDialog,
    private leaveService: Leaveservice,
    private signalrService: SignalrService
  ) {}

  ngOnInit(): void {
    this.loadLeaves();
    this.signalrService.employeeNotification$
    .subscribe((data) => {
      if(data.type == NOTIFICATION.LeaveAction){
        this.loadLeaves();
      }
    });
  }

  loadLeaves(event?: PageEvent) {
    const pageNumber = event?.pageIndex != null ? event.pageIndex + 1 : 1;
    const pageSize = event?.pageSize ?? this.pageSize;

    const payload = {
      pageNumber: pageNumber,
      pageSize: pageSize,
      month: this.selectedMonth ? this.selectedMonth : undefined,
      year: this.selectedYear ? this.selectedYear : undefined,
      status: this.status ?? undefined,
    };

    this.leaveService.getLeaves(payload).subscribe({
      next: (res) => {
        if (res.data?.data) {
          this.leaves = res.data.data;
        }
        this.total = res.data?.totalRecords ?? 0;

        this.pageIndex = payload.pageNumber - 1;
        this.pageSize = payload.pageSize;
        
        const today = new Date();
        today.setHours(0, 0, 0, 0);

        this.showaction =
          this.leaves.length > 0 &&
          this.leaves.some((leave) => {
            const start = new Date(leave.startDate);
            start.setHours(0, 0, 0, 0);

            return (
              leave.status === LeaveStatus.Pending ||
              (leave.status === LeaveStatus.Approved && today <= start)
            );
          });
      },

      error: (err) => {
        this.toastersevice.error(err.error.message);
      },
    });
  }

  openAddLeave() {
    const ref = this.dialog.open(LeaveDialogComponent, {
      width: '450px',
      maxWidth: '100vw',
      autoFocus: false,
      disableClose: true,
    });

    ref.afterClosed().subscribe((result: LeaveRequest) => {
      if (!result) return;

      this.leaveService.leaveRequest(result).subscribe({
        next: (res) => {
          this.toastersevice.success(res.message);
          this.loadLeaves();
        },

        error: (err) => {
          this.toastersevice.error(err.error.message);
        },
      });
    });
  }

  openFilter() {
    this.isFilterOpen = true;
  }
  closeFilter() {
    this.isFilterOpen = false;
  }
  onFilter(value: LeaveFilter) {
    this.selectedMonth = value?.month ?? null;
    this.selectedYear = value?.year ?? null;
    this.status = value.status;

    this.loadLeaves();
  }
  handleAction(event: { action: string; row: number }): void {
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
        this.leaveService.cancelLeave(event.row).subscribe({
          next: (res) => {
            this.loadLeaves();
            this.toastersevice.success(res.message);
          },
          error: (err) => {
            this.toastersevice.error(err.error.message);
          },
        });
      }
    });
  }
}
