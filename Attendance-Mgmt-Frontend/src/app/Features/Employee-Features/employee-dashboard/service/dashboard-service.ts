import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';

export interface AttendancePieChart {
  present: number;
  absent: number;
  firstHalf: number;
  secondHalf: number;
}

export interface EmployeeDashboardHolidayResponse {
  name: string;
  date: string;
}

export interface EmployeeDashboardSummary {
  availablePaidLeave: number;
  usedPaidLeave: number;
  presentDays: number;
  absentDays: number;
  firstHalfDays: number;
  secondHalfDays: number;
}

@Injectable({
  providedIn: 'root',
})
export class DashboardService {
    constructor(private http : HttpClient) {}

    private apiurl = environment.apiUrl;

    getStateData() : Observable<ApiResponse<EmployeeDashboardSummary>>{
      return this.http.get<ApiResponse<EmployeeDashboardSummary>>(`${this.apiurl}${API_ROUTES.DASHBOARD.STATEDATA}`);
    }
    getHolidayData() : Observable<ApiResponse<EmployeeDashboardHolidayResponse[]>>{
      return this.http.get<ApiResponse<EmployeeDashboardHolidayResponse[]>>(`${this.apiurl}${API_ROUTES.DASHBOARD.UPCOMINGHOLIDAY}`);
    }
    getPieData() : Observable<ApiResponse<AttendancePieChart>>{
      return this.http.get<ApiResponse<AttendancePieChart>>(`${this.apiurl}${API_ROUTES.DASHBOARD.PIEDATA}`);
    }


}
