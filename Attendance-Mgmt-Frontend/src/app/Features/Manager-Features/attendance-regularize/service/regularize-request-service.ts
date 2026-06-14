import { Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import {
  AttendaceRegularizePagedDto,
  AttendanceRegularizeGridRequest,
} from '../../../Employee-Features/attendance-regularize-request/service/attendaceregularizeservice';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';
import { LeaveRequestAction } from '../../leave-request/Service/leave-requestservice';

@Injectable({
  providedIn: 'root',
})

export class RegularizeRequestService {
  constructor(private http: HttpClient) {}
  private apiurl = environment.apiUrl;

  getAllRegularizedRequests(
    request: AttendanceRegularizeGridRequest
  ): Observable<ApiResponse<AttendaceRegularizePagedDto>> {
    return this.http.post<ApiResponse<AttendaceRegularizePagedDto>>(
      `${this.apiurl}${API_ROUTES.ATTENDANCE.MANAGER_ATTENDANCE_REGULARIZE}`,
      request
    );
  }
  rejectRegularizeRequest(request: LeaveRequestAction): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(
      `${this.apiurl}${API_ROUTES.ATTENDANCE.REJECT_REGULARIZE_REQUEST}`,
      request
    );
  }
  approveRegularizeRequest(request: LeaveRequestAction): Observable<ApiResponse<null>> {
    return this.http.put<ApiResponse<null>>(
      `${this.apiurl}${API_ROUTES.ATTENDANCE.APPROVE_REGULARIZE_REQUEST}`,
      request
    );
  }
}
