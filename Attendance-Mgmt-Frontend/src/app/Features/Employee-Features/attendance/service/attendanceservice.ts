import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';

export interface CalendarCell {
  day: AttendanceDay | null;   
  dayNumber: number | null;
}

export interface AttendanceDay {
  attendanceId:number;
  date: string;           
  dayType: DayType;
  status: AttendanceStatus;
  attendanceType: AttendanceType;
  isMarkable: boolean;
  isEditable: boolean;
  holidayName: string | null;
  leaveType : string | null;
}

export interface AttendanceData {
  employeeId: number;
  month: string;          
  days: AttendanceDay[];
}
export interface AttendanceRequestDto
{
  month : number,
  year: number
}
export enum AttendanceStatusEnum {
  Absent = 0,
  Present = 1,
  FirstHalf=2,
  SecondHalf=3
}

export enum AttendanceTypeenum {
  WFO = 1,
  WFH = 2
}
export enum AttendanceStatus {
  Present = 'Present',
  Absent = 'Absent',
  FirstHalf='FirstHalf',
  SecondHalf='SecondHalf',
  FullDay = 'FullDay'
}

export enum AttendanceType {
  WFO = 'WFO',
  WFH = 'WFH'
}

export enum DayType {
  Working = 'Working',
  WeekEnd = 'Weekend',
  PublicHoliday = 'Public Holiday',
  Today='Today'
}
export interface FillAttendanceRequest {
  attendanceStatus: AttendanceStatusEnum;
  attendanceType: AttendanceTypeenum | null;
  date: string;
}
export interface AttendaceRegularizeRequestDto {
  attendanceId: number;
  prviousStatus: number;
  requestedStatus: number | null;
  previousType: number;
  requestedType: number | null;
  reason: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class Attendanceservice {
  constructor(private http : HttpClient){}

  private apiurl = environment.apiUrl;

  getAttendance(request : AttendanceRequestDto) : Observable<ApiResponse<AttendanceData>>
  {
    return this.http.post<ApiResponse<AttendanceData>>(`${this.apiurl}${API_ROUTES.ATTENDANCE.GET_ATTENDANCE}`,request);
  }
  fillAttendance(request : FillAttendanceRequest) : Observable<ApiResponse<null>>{
    return this.http.post<ApiResponse<null>>(`${this.apiurl}${API_ROUTES.ATTENDANCE.FILL_ATTENDANCE}`,request)
  }
  attendanceRegularize(request :AttendaceRegularizeRequestDto) : Observable<ApiResponse<null>>{
    return this.http.post<ApiResponse<null>>(`${this.apiurl}${API_ROUTES.ATTENDANCE.APPLY_ATTENDANCE_REGULARIZE}`,request);
  }
}