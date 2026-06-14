import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import { Observable } from 'rxjs';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';
import { ApiResponse } from '../../../../Models/Api-Response-Model';

export interface HolidayDto {
  name: string;
  date: string; 
}
export interface Holiday{
  id:number;
  name: string;
  date: string; 
}
@Injectable({
  providedIn: 'root',
})
export class HolidayService {

  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getByYear(year: number): Observable<ApiResponse<Holiday[]>> {
    return this.http.get<ApiResponse<Holiday[]>>(`${this.baseUrl}${API_ROUTES.PUBLIC_HOLIDAY.GET_HOLIDAY}/${year}`);
  }

  addHoliday(dto: HolidayDto): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(`${this.baseUrl}${API_ROUTES.PUBLIC_HOLIDAY.ADD_HOLIDAY}`, dto);
  }
  removeHoliday(id:number):Observable<ApiResponse<null>>{
    return this.http.delete<ApiResponse<null>>(`${this.baseUrl}${API_ROUTES.PUBLIC_HOLIDAY.DELETE_HOLIDAY}/${id}`);
  }
}
