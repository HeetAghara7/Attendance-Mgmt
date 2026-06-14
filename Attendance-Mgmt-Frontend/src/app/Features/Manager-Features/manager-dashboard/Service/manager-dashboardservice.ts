import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { Observable } from 'rxjs';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';

export interface LeaveRequest {
  name: string;
  startDate: string;
  endDate: string;
  totalDays: number;
  leaveType: string | null;
}
export interface HighestLeaveEmployeeResponse {
  id: number;
  name: string;
  leave: number;
}
export interface WeeklyAttendanceChartDto {
  day: string;
  presentCount: number;
  absentCount: number;
  halfDayCount: number;
}
@Injectable({
  providedIn: 'root',
})
export class ManagerDashboardservice {
    constructor(private http : HttpClient){}

    private apiurl = environment.apiUrl;

    getPendingLeave() : Observable<ApiResponse<LeaveRequest[]>>{
      return this.http.get<ApiResponse<LeaveRequest[]>>(`${this.apiurl}${API_ROUTES.DASHBOARD.MANAGER_PENDINGLEAVE}`);
    }
    getWeeklyAttendance() : Observable<ApiResponse<WeeklyAttendanceChartDto[]>>{
      return this.http.get<ApiResponse<WeeklyAttendanceChartDto[]>>(`${this.apiurl}${API_ROUTES.DASHBOARD.MANAGER_WEEKLYATTENDANCE}`);
    }
    getHighestLeave() : Observable<ApiResponse<HighestLeaveEmployeeResponse[]>>{
      return this.http.get<ApiResponse<HighestLeaveEmployeeResponse[]>>(`${this.apiurl}${API_ROUTES.DASHBOARD.MANAGER_HIGHESTLEAVE}`);
    }

}
