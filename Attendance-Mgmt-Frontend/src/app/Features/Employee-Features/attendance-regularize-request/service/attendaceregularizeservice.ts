import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { environment } from '../../../../../environments/environment';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';
import { HttpClient } from '@angular/common/http';

export interface AttendanceRegularizeGridRequest {
  pageNumber: number;
  pageSize: number;
  status: number | null;
  search?: string | null;
}
export interface AttendaceRegularizePagedDto {
  data: AttendaceRegularizeGridDto[];
  record: number;
}
export interface AttendaceRegularizeGridDto {
  id: number;
  name: string;
  reason : string;
  date:string
  currentStatus: string;
  requestedStatus: string | null;
  cuurentType: string;
  requestedType: string | null;
  status: string;
}

@Injectable({
  providedIn: 'root',
})
export class AttendaceregularizeService {
  constructor(private http: HttpClient) {}

  private apiurl = environment.apiUrl;

  getAttendanceRegularizations(
    request: AttendanceRegularizeGridRequest
  ): Observable<ApiResponse<AttendaceRegularizePagedDto>> {
    return this.http.post<ApiResponse<AttendaceRegularizePagedDto>>(
      `${this.apiurl}${API_ROUTES.ATTENDANCE.EMPLOYEE_ATTENDANCE_REGULARIZE}`,
      request
    );
  }
  cancelRegularizeRequest(id:number) {
    return this.http.put<ApiResponse<null>>(
      `${this.apiurl}${API_ROUTES.ATTENDANCE.CANCEL_REGULARIZE_REQUEST(id)}`,
      null
    );
  }
}
