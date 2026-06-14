import { Component, HostListener } from '@angular/core';
import {
  AttendanceDay,
  AttendanceRequestDto,
  Attendanceservice,
  AttendanceStatus,
  AttendanceStatusEnum,
  AttendanceType,
  AttendanceTypeenum,
  CalendarCell,
  DayType,
  FillAttendanceRequest,
} from './service/attendanceservice';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Toasterservice } from '../../../Core/Service/toaster-service';
import { MatDialog } from '@angular/material/dialog';
import { AttendanceRegularizeDialogComponent } from '../../../Shared/Dialog-Box/attendance-regularize-dialog/attendance-regularize-dialog.component';

@Component({
  selector: 'app-attendance',
  imports: [CommonModule, ReactiveFormsModule,FormsModule],
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.css',
})
export class AttendanceComponent {
  days: AttendanceDay[] = [];
  calendarCells: CalendarCell[] = [];
  currentMonth = '';
  monthLabel = '';
  loading = true;
  request = {} as AttendanceRequestDto;

  presentCount = 0;
  absentCount = 0;
  weekendCount = 0;
  holidayCount = 0;

  tooltipX = 0;
  tooltipY = 0;
  tooltipAbove = false;

  private readonly TOOLTIP_WIDTH = 260;
  private readonly TOOLTIP_HEIGHT = 240;
  private readonly OFFSET = 12;

  todayDay: AttendanceDay | null = null;
  selectedDay: AttendanceDay | null = null;
  selectedAttType: AttendanceType = AttendanceType.WFO;

  attendanceType = AttendanceType;
  sttendanceStatus = AttendanceStatus;
  dayType = DayType; 

  AttendanceStatusEnum = AttendanceStatusEnum;
  AttendanceTypeenum = AttendanceTypeenum;

  selectedStatusenum: AttendanceStatusEnum = AttendanceStatusEnum.Present;

  selectedTypeEnum: AttendanceTypeenum = AttendanceTypeenum.WFO;

  readonly weekHeaders = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

  constructor(private attendanceservice: Attendanceservice , private toasterService : Toasterservice,
      private dialog: MatDialog) {}

  ngOnInit(): void {
    const now = new Date();

    const year = now.getFullYear();
    const month = now.getMonth() + 1;

    this.currentMonth = `${year}-${String(month).padStart(2, '0')}`;

    this.request.year = year;
    this.request.month = month;

    this.loadAttendance(this.request);
  }

  loadAttendance(request: AttendanceRequestDto): void {
    this.loading = true;

    this.attendanceservice.getAttendance(request).subscribe({
      next: (res) => {
        if (res.data) {
          this.days = res.data.days;
          this.buildCalendar(this.currentMonth, res.data.days);
          this.buildSummary(res.data.days);
        }
        this.loading = false;
      },
      error : (err)=>{
        this.toasterService.error(err.error.message);
      }
    });
  }

  private buildCalendar(month: string, days: AttendanceDay[]): void {
    this.todayDay = null;
    const [year, mon] = month.split('-').map(Number);
    const date = new Date(year, mon - 1, 1);
    this.monthLabel = date.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });

    let startOffset = date.getDay();
    startOffset = startOffset === 0 ? 6 : startOffset - 1;

    const cells: CalendarCell[] = [];
    for (let i = 0; i < startOffset; i++) {
      cells.push({ day: null, dayNumber: null });
    }

    for (const day of days) {
      const date = new Date(day.date);
      const dayNumber = date.getDate();
      cells.push({
        day: day,
        dayNumber: dayNumber
      });
      if (day.isMarkable) {
        this.todayDay = day;
      }
    }
    this.calendarCells = cells;
  }

  private buildSummary(days: AttendanceDay[]): void {
    this.presentCount = days.filter((d) => d.status === AttendanceStatus.Present).length;
    this.absentCount = days.filter((d) => d.status === AttendanceStatus.Absent).length;
    this.weekendCount = days.filter((d) => d.dayType === DayType.WeekEnd).length;
    this.holidayCount = days.filter((d) => d.dayType === DayType.PublicHoliday).length;
  }

  getCellClass(cell: CalendarCell): string {

    if (!cell.day) return 'cell-empty';
  
    const d = cell.day;
    let base = '';
    if (d.isMarkable) {
      base = 'cell-today';
    }
    else if (d.dayType === DayType.WeekEnd) {
      base = 'cell-weekend';
    }
    else if (d.dayType === DayType.PublicHoliday) {
      base = 'cell-holiday';
    }
    else if (d.status === AttendanceStatus.Present) {
      base = 'cell-present';
    }
    else if (d.status === AttendanceStatus.FirstHalf) {
      base = 'cell-first-half-present';
    }
    else if (d.status === AttendanceStatus.SecondHalf) {
      base = 'cell-second-half-present';
    }
    else if (d.status === AttendanceStatus.Absent) {
      base = 'cell-absent';
    }
    else{
      base='cell-future';
    }
  
    let leave = '';
    if (d.leaveType === AttendanceStatus.FullDay) {
      leave = 'cell-absent';
    }
    else if (d.leaveType === AttendanceStatus.FirstHalf) {
      leave = 'cell-first-half-leave';
    }
    else if (d.leaveType === AttendanceStatus.SecondHalf) {
      leave = 'cell-second-half-leave';
    }
    return `${base} ${leave}`;
  }

  getCellLabel(cell: CalendarCell): string {
    if (!cell.day) return '';
    const d = cell.day;
    if (d.isMarkable) return DayType.Today;
    if (d.dayType ===  DayType.WeekEnd) return DayType.WeekEnd;
    if (d.dayType === DayType.PublicHoliday) return DayType.PublicHoliday;
    if (d.status === AttendanceStatus.Present) return AttendanceStatus.Present;
    if (d.status === AttendanceStatus.Absent) return AttendanceStatus.Absent;
    if (d.status === AttendanceStatus.FirstHalf) return AttendanceStatus.FirstHalf;
    if (d.status === AttendanceStatus.SecondHalf) return AttendanceStatus.SecondHalf
    if (d.leaveType===AttendanceStatus.FullDay)return 'Leave';
    return '';
  }

  onCellClick(cell: CalendarCell, event: MouseEvent): void {
    if (!cell.day) return;
    const d = cell.day;
  
    if (d.dayType === DayType.WeekEnd) return;
  
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const cellDate = new Date(d.date);
    const isFuture = cellDate > today;
  
    if (d.dayType !== DayType.PublicHoliday && !d.isMarkable && !d.isEditable && !d.status && isFuture) return;
  
    event.stopPropagation();
  
    if (this.selectedDay?.date === d.date) {
      this.closeDetail();
      return;
    }
  
    this.selectedDay = d;
    this.selectedAttType = AttendanceType.WFO;
    this.positionTooltip(event);
  }

  openToday(event: MouseEvent): void {
    if (!this.todayDay) return;
    this.selectedDay = this.todayDay;
    this.selectedAttType = AttendanceType.WFO;
    this.positionTooltip(event);
  }

  private positionTooltip(event: MouseEvent): void {
    const target = event.currentTarget as HTMLElement;
    const rect = target.getBoundingClientRect();
    const vw = window.innerWidth;
    const vh = window.innerHeight;

    const cellCenterX = rect.left + rect.width / 2;

    let x = cellCenterX - this.TOOLTIP_WIDTH / 2;
    x = Math.max(8, Math.min(x, vw - this.TOOLTIP_WIDTH - 8));

    const spaceBelow = vh - rect.bottom;
    const spaceAbove = rect.top;

    if (spaceBelow >= this.TOOLTIP_HEIGHT + this.OFFSET) {
      this.tooltipY = rect.bottom + this.OFFSET;
      this.tooltipAbove = false;
    } else if (spaceAbove >= this.TOOLTIP_HEIGHT + this.OFFSET) {
      this.tooltipY = rect.top - this.TOOLTIP_HEIGHT - this.OFFSET;
      this.tooltipAbove = true;
    } else {
      this.tooltipY = rect.bottom + this.OFFSET;
      this.tooltipAbove = false;
    }

    this.tooltipX = x;
  }

  @HostListener('window:resize')
  onResize(): void {
    this.closeDetail();
  }

  closeDetail(): void {
    this.selectedDay = null;
  }

  selectType(type: AttendanceType): void {
    this.selectedAttType = type;
  }

  markAttendance() {
    const payload: FillAttendanceRequest = {
      attendanceStatus: this.selectedStatusenum,
      attendanceType:
        this.selectedStatusenum ===
        this.AttendanceStatusEnum.Absent
          ? null
          : this.selectedTypeEnum,
      date: this.selectedDay!.date
    };
    this.attendanceservice
      .fillAttendance(payload)
      .subscribe({
        next: (res) => {
          this.selectedDay = null;
          this.toasterService.success(
            res.message
          );
          this.loadAttendance(this.request);
        },
        error: (err) => {
          this.toasterService.error(
            err?.error?.message
          );
        }
      });
  }
  requestCorrection(): void {
    this.closeDetail();
  }

  prevMonth(): void {
    const [y, m] = this.currentMonth.split('-').map(Number);
    const d = new Date(y, m - 2, 1);

    const year = d.getFullYear();
    const month = d.getMonth() + 1;
    this.currentMonth = `${year}-${String(month).padStart(2, '0')}`;

    this.request = {year , month};
    this.loadAttendance(this.request);
  }

  nextMonth(): void {
    const [y, m] = this.currentMonth.split('-').map(Number);
    const d = new Date(y, m, 1);

    const year = d.getFullYear();
    const month = d.getMonth() + 1;
    this.currentMonth = `${year}-${String(month).padStart(2, '0')}`;

    this.request = {year , month};
    this.loadAttendance(this.request);
  }

  onRegularize(): void {
    const dialogRef = this.dialog.open(
      AttendanceRegularizeDialogComponent,
      {
        width: '500px',
        disableClose: true,
        data: this.selectedDay
      }
    );
  
    dialogRef.afterClosed().subscribe((result) => {
      if (!result) {
        return;
      }
      this.attendanceservice
        .attendanceRegularize(result)
        .subscribe({
          next: (response) => {
            this.toasterService.success(response.message);
          },
          error: (error) => {
            this.toasterService.error(error.error?.message);
          }
        });
    });
  }
}