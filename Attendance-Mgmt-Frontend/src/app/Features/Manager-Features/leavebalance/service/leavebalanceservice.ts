import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { environment } from '../../../../../environments/environment';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';


export interface Employee{
  id: number;
  name : string ;
}
export interface LeaveBalanceResponse {
  id :number;
  name : string;
  year : number;
  balances : LeaveBalance[];
}
export interface LeaveBalance{
  year : number
  allocatedPaidLeave : number;
  totalPaidLeave : number;
  usedPaidLeave :number;
  usedUnpaidLeave: number;
  carryForwardPaidLeave : number;
}
export interface ReportRequest{
  year : number;
  type:number;
  month?:number|null;
}
export enum ReportType {
  AttendanceReport = 0,
  LeaveBalanceReport = 1
}
@Injectable({
  providedIn: 'root',
})
export class Leavebalanceservice {
    constructor(private http : HttpClient){}

    private apiurl = environment.apiUrl; 

    getEmployee() : Observable<ApiResponse<Employee[]>>{
      return this.http.get<ApiResponse<Employee[]>>(`${this.apiurl}${API_ROUTES.LEAVEBALANCE.EMPLOYEE}`);
    }
    getLeavebalance(employeeId:number,year:number) : Observable<ApiResponse<LeaveBalanceResponse>>{
      return this.http.get<ApiResponse<LeaveBalanceResponse>>(`${this.apiurl}${API_ROUTES.LEAVEBALANCE.GETLEAVEBALANCE}`,{
        params: {
          Year: year,
          EmployeeId: employeeId
        }
      });
    }
    exportCSV(request:ReportRequest) : Observable<Blob>{
      return this.http.post(`${this.apiurl}${API_ROUTES.LEAVEBALANCE.EXPORTCSV}`,request,{ responseType: 'blob' });
    }

}
