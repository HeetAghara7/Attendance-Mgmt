import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../../Models/Api-Response-Model';
import { API_ROUTES } from '../../Constant/ConstApiRoutes';
export interface Profile
{
  name: string;
  email: string;
  mobileNumber: string;
}
@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  constructor(private http : HttpClient){}
  private apiurl = environment.apiUrl;
  getProfile() : Observable<ApiResponse<Profile>>{
    return this.http.get<ApiResponse<Profile>>(`${this.apiurl}${API_ROUTES.USER.GET_PROFILE}`)
  }
}
