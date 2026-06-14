import { Component, inject, Inject } from '@angular/core';
import { EmployeeService, UserRequestDto } from './Service/employee-service';
import { DataTableComponent } from '../../../Reusable/data-table/data-table.component';
import { FilterPanelComponent } from '../../../Reusable/filter-panel/filter-panel.component';
import { FilterField } from '../../../Models/Filter-models';
import { CommonModule } from '@angular/common';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { FormsModule } from '@angular/forms';
import { FilterType, SortingDirection, swalConfig } from '../../../Constant/OtherConst';
import { AddEmployeeDialogComponent } from '../../../Shared/Dialog-Box/add-employee-dialog/add-employee-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import Swal from 'sweetalert2';
import { Router } from '@angular/router';
import { APP_ROUTES } from '../../../Constant/ConstAppRoutes';
import { UserFilter } from '../../../Models/Filter-Model';
interface User {
  id: number;
  name: string;
  email: string;
  mobileNumber: string;
  isActive: boolean;
}

@Component({
  selector: 'app-employees',
  imports: [DataTableComponent, FilterPanelComponent, CommonModule,FormsModule],
  templateUrl: './employees.component.html',
  styleUrl: './employees.component.css',
})
export class EmployeesComponent {
  users: User[] = [];
  total = 0;
  isFilterOpen = false;
  statusFilter: number | null = null;
  isActive: boolean = true;
  filterConfig: FilterField[] = [
    {
      key: 'status',
      label: 'Status',
      type: FilterType.SELECT,
      options: [
        { label: 'Active', value: 'true' },
        { label: 'Inactive', value: 'false' },
      ],
    },
  ];
  activeFilters: string[] = [];
  pageIndex = 0;
  pageSize = 10;

  sortBy = 'id';
  sortDir = SortingDirection.ASC;
  columns = [
    { key: 'id', label: 'ID', sortable: true },
    { key: 'name', label: 'Name', sortable: true },
    { key: 'email', label: 'Email', sortable: true },
    { key: 'mobileNumber', label: 'Mobile' },
    { key: 'isActive', label: 'Status' },
  ];
  constructor(private userService: EmployeeService, private toastersevice: Toasterservice , private dialog: MatDialog,
    private router: Router) {}
  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(event?: {
    pageIndex?: number;
    pageSize?: number;
    sortBy?: string;
    sortDir?: SortingDirection;
  }): void {
    if (event?.pageIndex !== undefined) {
      this.pageIndex = event.pageIndex;
      this.pageSize = event.pageSize!;
    }
  
    if (event?.sortBy) {
      this.sortBy = event.sortBy;
      this.sortDir = event.sortDir!;
    }
  
    const request = {
      pageNumber: this.pageIndex + 1,
      pageSize: this.pageSize,
      sortBy: this.sortBy,
      sortDir: this.sortDir,
      isActive: this.isActive,
    };
  
    this.userService.getUsersGrid(request).subscribe((res) => {
      this.users = res.data;
      this.total = res.record;
    });
  }

  handleAction(event: { action: string; row: number }): void {
    Swal.fire({
      title: swalConfig.title,
      text: swalConfig.text,
      icon: swalConfig.icon,
      showCancelButton: true,
      confirmButtonColor: swalConfig.confirmButtonColor,
      cancelButtonColor: swalConfig.cancelButtonColor,
      confirmButtonText: swalConfig.confirmButtonText,
      cancelButtonText: swalConfig.cancelButtonText
    }).then((result) => {
  
      if (result.isConfirmed) {
        this.userService.deleteEmployee(event.row).subscribe({
          next: (res) => {
            this.loadUsers();
            this.toastersevice.success(res.message);
          },
          error: (err) => {
            this.toastersevice.error(err.error.message);
          },
        });
      }
    });
  }
  onFilter(value: UserFilter ) {
    const statusValue = value.status;
    if (statusValue == 'false') {
      this.isActive = false;
    } else {
      this.isActive = true;
    }
    this.loadUsers();
  }
  openFilter() {
    this.isFilterOpen = true;
  }
  closeFilter() {
    this.isFilterOpen = false;
  }
  openAddEmployee() {
    const ref = this.dialog.open(AddEmployeeDialogComponent, {
      width: '450px',
      maxWidth: '100vw',
      autoFocus: false,
      disableClose: true,
    });
    ref.afterClosed().subscribe((result: UserRequestDto) => {
      if (!result) return;
      this.userService.addEmployee(result).subscribe({
        next: (res) => {
          this.toastersevice.success(res.message);
          this.loadUsers();
        },
        error: (err) => {
          this.toastersevice.error(err.error.message);
        },
      });
    });
  }
  viewEmployee(employee: number): void
  {
    this.router.navigate([
      APP_ROUTES.MANAGER_ATTENDANCE_DETAIL,
      employee
    ]);
  }
}
