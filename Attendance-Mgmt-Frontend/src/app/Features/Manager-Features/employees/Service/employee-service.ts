import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment';
import { ApiResponse } from '../../../../Models/Api-Response-Model';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';

export interface User {
  id: number;
  name: string;
  email: string;
  mobileNumber: string;
  isActive: boolean;
}
export interface UserGridRequestDto {
  pageNumber: number;
  pageSize: number;
  sortBy?: string;
  sortDir?: string;
}
export interface UserGridItem {
  id: number;
  name: string;
  email: string;
  mobileNumber: string;
  isActive: boolean;
}
export interface UserGridResponse {
  data: UserGridItem[];
  record: number;
}
export interface UserRequestDto{
  name:string;
  email:string;
  phoneNumber : string;
  password:string;
}
@Injectable({
  providedIn: 'root',
})

export class EmployeeService {
  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getUsersGrid(request: UserGridRequestDto): Observable<UserGridResponse> {
    return this.http.post<UserGridResponse>(`${this.baseUrl}${API_ROUTES.USER.GET_USER_GRID}`, request);
  }
  deleteEmployee(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(
      `${this.baseUrl}${API_ROUTES.USER.DELETE_EMPLOYEE(id)}`
    );
  }
  addEmployee(request : UserRequestDto) : Observable<ApiResponse<null>>{
    return this.http.post<ApiResponse<null>>(`${this.baseUrl}${API_ROUTES.USER.ADD_EMPLOYEE}`, request);
  }
}
