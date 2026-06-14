import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { environment } from '../../../../../environments/environment';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';

export interface AttendanceDetail {
  date: string;
  status: string;
  type: string;
  holiday: string | null;
  leave : string |null;
}

export interface AttendanceResponse {
  employeeName: string;
  presentDays: number;
  absentDays: number;
  holidayDays: number;
  weekendDays: number;
  totalWorkingDays: number;
  days: AttendanceDetail[];
}
export interface getAttendanceDetail{
  month : number;
  year :number;
  employeeId:number
}
@Injectable({
  providedIn: 'root',
})

export class AttendanceDetailService {

  private apiUrl =environment.apiUrl;
  constructor(private http : HttpClient){}

  getAttendanceDetail(request :getAttendanceDetail ) : Observable<ApiResponse<AttendanceResponse>>{
    return this.http.post<ApiResponse<AttendanceResponse>>(`${this.apiUrl}${API_ROUTES.ATTENDANCE.MANAGER_ATTENDANCEDETAIL}`,request);
  }
}
