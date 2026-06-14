import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../../../environments/environment';
import { Observable } from 'rxjs';
import { LeaveBalance } from '../../../Manager-Features/leavebalance/service/leavebalanceservice';
import { API_ROUTES } from '../../../../Constant/ConstApiRoutes';
import { ApiResponse } from '../../../../Models/Api-Response-Model';

@Injectable({
  providedIn: 'root',
})
export class Leavebalanceservice {
  constructor(private http :HttpClient){}

  private apiUrl =environment.apiUrl;

  getLeaveBalance() :Observable<ApiResponse<LeaveBalance[]>>{
    return this.http.get<ApiResponse<LeaveBalance[]>>(`${this.apiUrl}${API_ROUTES.LEAVEBALANCE.LEAVEBALANCE}`);
  }
}
