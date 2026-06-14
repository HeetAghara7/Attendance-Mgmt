import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import {
  AttendanceDetail,
  AttendanceDetailService,
  AttendanceResponse
} from './service/attendance-detailservice';
import {
  AttendanceStatus,
  DayType
} from '../../Employee-Features/attendance/service/attendanceservice';
import { Location } from '@angular/common';
interface CalendarCell {
  day: AttendanceDetail | null;
  dayNumber: number | null;
}

@Component({
  selector: 'app-attendance-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './attendance-details.component.html',
  styleUrls: ['./attendance-details.component.css'],
})

export class AttendanceDetailsComponent implements OnInit {

  employeeId = 0;

  currentMonth = new Date().getMonth() + 1;
  currentYear = new Date().getFullYear();

  monthLabel = '';

  AttendanceStatus = AttendanceStatus;

  attendanceData: AttendanceResponse = {
    employeeName: '',
    presentDays: 0,
    absentDays: 0,
    holidayDays: 0,
    weekendDays: 0,
    totalWorkingDays: 0,
    days: []
  };

  calendarCells: CalendarCell[] = [];

  weekDays = ['Mon','Tue','Wed','Thu', 'Fri','Sat','Sun'];

  constructor(
    private route: ActivatedRoute,
    private attendanceService: AttendanceDetailService,
    private location : Location
  ) { }

  ngOnInit(): void {

    this.employeeId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    this.loadAttendance();
  }

  loadAttendance(): void {

    const payload = {
      month: this.currentMonth,
      year: this.currentYear,
      employeeId: this.employeeId
    };

    this.attendanceService
      .getAttendanceDetail(payload)
      .subscribe({
        next: (response) => {

          if (response.data) {

            this.attendanceData = response.data;

            this.generateCalendar();
          }
        }
      });
  }

  generateCalendar(): void {

    const month =
      `${this.currentYear}-${String(this.currentMonth).padStart(2, '0')}`;

    const [year, mon] =
      month.split('-').map(Number);

    const date = new Date(
      year,
      mon - 1,
      1
    );

    this.monthLabel =
      date.toLocaleDateString(
        'en-US',
        {
          month: 'long',
          year: 'numeric'
        }
      );

    let startOffset = date.getDay();

    startOffset =
      startOffset === 0
        ? 6
        : startOffset - 1;

    const cells: CalendarCell[] = [];

    for (let i = 0; i < startOffset; i++) {

      cells.push({
        day: null,
        dayNumber: null
      });
    }

    for (const day of this.attendanceData.days) {

      const currentDate =
        new Date(day.date);

      cells.push({
        day: day,
        dayNumber: currentDate.getDate()
      });
    }

    this.calendarCells = cells;
  }

  previousMonth(): void {

    this.currentMonth--;
    if (this.currentMonth === 0) {
      this.currentMonth = 12;
      this.currentYear--;
    }

    this.loadAttendance();
  }

  nextMonth(): void {

    this.currentMonth++;
    if (this.currentMonth === 13) {
      this.currentMonth = 1;
      this.currentYear++;
    }
    this.loadAttendance();
  }

  getStatusClass(
    day: AttendanceDetail | null
  ): string {
  
    if (!day) {
      return 'cell-empty';
    }
    if (day.type === DayType.WeekEnd) {
      return 'cell-weekend';
    }
    if (day.type === DayType.PublicHoliday) {
      return 'cell-holiday';
    }
  
    let base = '';
    if (day.status === AttendanceStatus.Present) {
      base = 'cell-present';
    }
    else if (day.status === AttendanceStatus.FirstHalf) {
      base = 'cell-first-half-present';
    }
    else if (day.status === AttendanceStatus.SecondHalf) {
      base = 'cell-second-half-present';
    }
    else if (day.status === AttendanceStatus.Absent) {
      base = 'cell-absent';
    }
    else {
      base = '';
    }

    let leave = '';
    if (day.leave === AttendanceStatus.FullDay) {
      leave = 'cell-absent';
    }
    if (day.leave === AttendanceStatus.FirstHalf) {
      leave = 'cell-first-half-leave';
    }
    if (day.leave === AttendanceStatus.SecondHalf) {
      leave = 'cell-second-half-leave';
    }
    return `${base} ${leave}`;
  }
  goBack(){
    this.location.back();
  }
  
}