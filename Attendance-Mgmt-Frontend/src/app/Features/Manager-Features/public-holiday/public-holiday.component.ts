import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Holiday, HolidayDto, HolidayService } from './service/holiday-service';
import { AddHolidayDialogComponent } from '../../../Shared/Dialog-Box/add-holiday-dialog/add-holiday-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import Swal from 'sweetalert2';
import { swalConfig } from '../../../Constant/OtherConst';

@Component({
  selector: 'app-public-holidays',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule],
  templateUrl: './public-holiday.component.html',
  styleUrls: ['./public-holiday.component.css']
})
export class PublicHolidayComponent implements OnInit {
  holidays: Holiday[] = [];
  isLoading = false;
  isSaving = false;
  showModal = false;
  selectedYear: number;
  years: number[] = [];
  today: string;
  errorMessage = '';
  successMessage = '';
  currentyear:number;

  constructor(private dialog:MatDialog ,private holidayService: HolidayService , private toasterService : Toasterservice) {
    const now = new Date();
    this.selectedYear = now.getFullYear();
    this.today = now.toISOString().split('T')[0];
    this.currentyear = this.selectedYear;
    for (let y = this.selectedYear - 2; y <= this.selectedYear + 2; y++) {
      this.years.push(y);
    }
  }

  ngOnInit(): void {
    this.fetchHolidays();
  }

  fetchHolidays(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.holidayService.getByYear(this.selectedYear).subscribe({
      next: (res) => {
        if(res.data)
        {
          this.holidays = res.data.sort((a, b) =>
            new Date(a.date).getTime() - new Date(b.date).getTime()
          );
        }
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  onYearChange(): void {
    this.fetchHolidays();
  }
  openHolidayDialog() {

    const ref = this.dialog.open(
      AddHolidayDialogComponent,
      {
        width: '450px',
        maxWidth: '100vw',
        autoFocus: false,
        disableClose: true,
        panelClass: 'holiday-dialog-panel',
        data: {
          selectedYear: this.selectedYear
        }
      }
    );
    ref.afterClosed().subscribe((result:HolidayDto) => {
      if (!result) return;
      this.isSaving = true;
      this.holidayService.addHoliday(result).subscribe({
        next: (res) => {
          this.isSaving = false;
          this.toasterService.success(res.message);
          this.fetchHolidays();
        },
        error: (err) => {
          this.isSaving = false;
          this.toasterService.error(err.error.message);
        }
      });
    });
  }
  getDay(dateStr: string): string {
    return new Date(dateStr).getDate().toString().padStart(2, '0');
  }

  getMonthName(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('en-IN', { month: 'short' });
  }

  getDayName(dateStr: string): string {
    return new Date(dateStr).toLocaleDateString('en-IN', { weekday: 'short' });
  }
  removeHoliday(id: number) {
    Swal.fire({
      title: swalConfig.title,
      text: swalConfig.text,
      icon: swalConfig.icon,
      showCancelButton: true,
      confirmButtonColor: swalConfig.confirmButtonColor,
      cancelButtonColor: swalConfig.cancelButtonColor,
      confirmButtonText: swalConfig.confirmButtonText,
      cancelButtonText:swalConfig.cancelButtonText
    }).then((result) => {
      if (result.isConfirmed) {
        this.holidayService.removeHoliday(id).subscribe({
          next: (res) => {
            this.toasterService.success(res.message);
            this.fetchHolidays();
          },
          error: (err) => {
            this.toasterService.error(err.error.message);
          }
        });
      }
    });
  }
}
