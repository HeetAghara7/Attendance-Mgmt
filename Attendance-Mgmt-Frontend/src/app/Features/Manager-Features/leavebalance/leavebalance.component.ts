import { Component } from '@angular/core';
import { Employee, LeaveBalance, Leavebalanceservice, ReportType } from './service/leavebalanceservice';
import { Router } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { DateFilterOptions } from '../../../Models/Filter-Model';
import { DOWNLOADED } from '../../../Constant/OtherConst';

@Component({
  selector: 'app-leavebalance',
  imports: [FormsModule,ReactiveFormsModule,CommonModule],
  templateUrl: './leavebalance.component.html',
  styleUrl: './leavebalance.component.css',
})
export class LeavebalanceComponent {
  constructor(private leavebalanceService: Leavebalanceservice,  private router: Router,
    private toasterService : Toasterservice
  ) {}

  employees: Employee[] = [];
  balance  : LeaveBalance [] = []; 
  selectedEmployeeId: number = 0;
  selectedYear: number = new Date().getFullYear();
  years: number[] = [];
  employeeName:string ='';
  isExportDialogOpen = false;
  reportRequest = {
    year: new Date().getFullYear(),
    type: 0,
    month: null
  };
  months = DateFilterOptions.MONTHS;
  ngOnInit(): void {

    this.loadEmployee();
    const currentYear = new Date().getFullYear();
    for (let i = currentYear; i >= currentYear - 1; i--) {
      this.years.push(i);
    }
  }

  loadEmployee(): void {
    this.leavebalanceService.getEmployee().subscribe({
      next: (res) => {
        this.employees = res.data ?? [];
      },
      error: (err) => {
        this.toasterService.error(err.error.message);
      }
    });
  }
  searchLeaveBalance(): void {

    if (!this.selectedEmployeeId) {
      alert('Please select employee');
      return;
    }
  
    this.leavebalanceService
      .getLeavebalance(
        this.selectedEmployeeId,
        this.selectedYear
      )
      .subscribe({
        next: (res) => {
          this.balance=res.data?.balances ?? [];
          this.employeeName = res.data?.name ?? '';
        },
        error: (err) => {
          this.toasterService.error(err.error.message);
        }
      });
  }
  exportCsv(): void {

    const payload = {
      year: this.reportRequest.year,
      type: this.reportRequest.type,
      month:
        this.reportRequest.type ===
        ReportType.AttendanceReport
          ? this.reportRequest.month
          : null
    };
    this.isExportDialogOpen = false;
    this.leavebalanceService.exportCSV(payload).subscribe({
      next: (res: Blob) => {

      const url =window.URL.createObjectURL(res);

      const a =document.createElement('a');

      a.href = url;

      const fileName =
      payload.type === 0
        ? `AttendanceReport_${payload.year}_${payload.month}.csv`
        : `LeaveBalance_${payload.year}.csv`;
    
      a.download = fileName;

      a.click();

      window.URL.revokeObjectURL(url);

        this.toasterService.success(
          DOWNLOADED
        );
      },
      error:(err)=>{
        this.toasterService.error(err.error.message);
      }
    })
  }
}
