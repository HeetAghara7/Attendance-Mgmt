import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';
import { ApiResponse } from '../../../Models/Api-Response-Model';
import { API_ROUTES } from '../../../Constant/ConstApiRoutes';

export interface loginresponse{
  name:string;
  email:string;
  accessToken:string;
  accesstokenexpireat:string;
  role:string
}
export interface LoginRequest {
  email: string;
  password: string;
}
export enum UserRole {
  Manager = 'Manager',
  Employee = 'Employe'
}
@Injectable({
  providedIn: 'root',
})

export class Loginservice {
  constructor(private http : HttpClient) {}
  private apiurl = environment.apiUrl;

  login(credential : LoginRequest) : Observable<ApiResponse<loginresponse>>{
    return this.http.post<ApiResponse<loginresponse>>(`${this.apiurl}${API_ROUTES.AUTH.LOGIN}` , credential);
  }
}