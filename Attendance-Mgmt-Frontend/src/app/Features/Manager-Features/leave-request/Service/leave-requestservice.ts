import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { LeaveGridRequest } from '../../../Employee-Features/leave/service/leaveservice';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';
import { LeaveStatusOptions } from '../../../../Models/Filter-Model';


export interface LeaveRequest {
  id: number;
  employeeId: number;
  name: string;
  reason: string;
  startDate: string;
  endDate: string;
  totalDay: number;
  leaveStatus: string;
  leaveType: string;
}

export interface LeaveRequestResponse {
  totalRecored: number;
  data: LeaveRequest[];
}
export  enum LeaveStatus{
  Pending = 'Pending',
  Approved = 'Approved',
  Rejected = 'Rejected'
}
export interface LeaveFilter {
  month?: number | null;
  year?: number | null;
  status: LeaveStatusOptions |null ; 
}
export interface LeaveRequestAction{
  id: number
  managerComment:string
}

@Injectable({
  providedIn: 'root',
})
export class LeaveRequestservice {
  constructor(private http : HttpClient){}
  private apiurl =environment.apiUrl
  getLeaveRequests(request : LeaveGridRequest): Observable<ApiResponse<LeaveRequestResponse>> {
      return this.http.post<ApiResponse<LeaveRequestResponse>>(`${this.apiurl}${API_ROUTES.LEAVE.MANAGER_LEAVE_GRID}`,request);
  }

  approveLeaveRequest(request : LeaveRequestAction):Observable<ApiResponse<null>>{
    return this.http.put<ApiResponse<null>>(`${this.apiurl}${API_ROUTES.LEAVE.LEAVE_REQUEST_APPROVE}`,request);
  }
  rejectLeaveRequest(request : LeaveRequestAction):Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(`${this.apiurl}${API_ROUTES.LEAVE.LEAVE_REQUEST_REJECT}`,request);
  }
}
