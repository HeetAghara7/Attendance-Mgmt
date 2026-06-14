import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { AuthCookieService } from './AuthCookieService';
import { environment } from '../../../environments/environment';
import { NOTIFICATION } from '../../Constant/OtherConst';
import { API_ROUTES } from '../../Constant/ConstApiRoutes';

@Injectable({
  providedIn: 'root'
})
export class SignalrService {

  private hubConnection!: signalR.HubConnection;

  private leaveNotificationSource = new Subject<any>();

  leaveNotification$ =this.leaveNotificationSource.asObservable();

  private employeeNotificationSource =new Subject<any>();

  employeeNotification$ =this.employeeNotificationSource.asObservable();

  constructor(
    private cookieService: AuthCookieService
  ) {}

  startConnection(): void {

    if (
      this.hubConnection &&
      this.hubConnection.state === signalR.HubConnectionState.Connected
    ) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(API_ROUTES.SIGNALR.NOTIFICATION, {
        accessTokenFactory: () =>
          this.cookieService.getAccessToken()!
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.None)
      .build();

    this.hubConnection
      .start()
      .then(() => {
        this.hubConnection.on(
          NOTIFICATION.ManagerNotification,
          (data) => {
            this.leaveNotificationSource.next(data);
          }
        );

        this.hubConnection.on(
          NOTIFICATION.EmployeeNotification,
          (data) => {
            this.employeeNotificationSource.next(data);
          }
        );

      })
      .catch(err => {
        console.error(err);
      });
  }

  stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }
  }
}