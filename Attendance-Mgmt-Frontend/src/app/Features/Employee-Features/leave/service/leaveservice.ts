import { Injectable } from '@angular/core';
import { LeaveType } from '../../../../Constant/OtherConst';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { environment } from '../../../../../environments/environment';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';
import { LeaveStatusOptions } from '../../../../Models/Filter-Model';

export interface LeaveRequest
{
  reason : string;
  startDate : string;
  endDate : string;
  leaveType :LeaveType;
}
export interface LeaveGridRequest{
  pageNumber:number;
  pageSize:number;
  month?:number;
  year?:number;
  status?:LeaveStatusOptions | null;
  search?:string
}
export interface LeaveResponseItem{
  id : number;
  startDate:string;
  endDate:string;
  totalDays:number;
  reason:string;
  status:string;
  type:string;
  managerComment:string;
}
export interface LeaveResponse{
  totalRecords:number;
  data:LeaveResponseItem[];
} 
export interface PageEvent {
  pageIndex: number;
  pageSize: number;
}
@Injectable({
  providedIn: 'root',
})
export class Leaveservice {

  private apiurl =environment.apiUrl;

  constructor(private http : HttpClient){}

  leaveRequest(request : LeaveRequest) : Observable<ApiResponse<null>>{
    return this.http.post<ApiResponse<null>>(`${this.apiurl}${API_ROUTES.LEAVE.LEAVE_REQUEST}`, request);
  }
  getLeaves(request : LeaveGridRequest) : Observable<ApiResponse<LeaveResponse>>{
    return this.http.post<ApiResponse<LeaveResponse>>(`${this.apiurl}${API_ROUTES.LEAVE.LEAVE_GRID}`,request);
  }
  cancelLeave(id : number) : Observable<ApiResponse<null>>{
    return this.http.patch<ApiResponse<null>>(`${this,this.apiurl}${API_ROUTES.LEAVE.CANCEL_LEAVE_REQUEST(id)}`,null);
  }
}
