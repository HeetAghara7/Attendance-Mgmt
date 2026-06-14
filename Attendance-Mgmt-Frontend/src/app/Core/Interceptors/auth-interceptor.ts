import { Injectable, inject } from '@angular/core';
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { AuthCookieService } from '../Service/AuthCookieService';
import { APP_ROUTES } from '../../Constant/ConstAppRoutes';
import { AuthorizationTokenNAme } from '../../Constant/OtherConst';
import { Toasterservice } from '../Service/toaster-service';

@Injectable({providedIn : 'root'})
export class AuthInterceptor implements HttpInterceptor {

  private authService = inject(AuthCookieService);
  private router = inject(Router);
  private toasterService = inject(Toasterservice);
  intercept(
    req: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {

    const token = this.authService.getAccessToken();
    let authReq = req;

    if (token) {
      authReq = req.clone({
        setHeaders: {
          Authorization: `${AuthorizationTokenNAme} ${token}`
        }
      });
    }

    return next.handle(authReq).pipe(
      catchError((error: HttpErrorResponse) => {

        if (error.status === 401) {
          this.authService.clearAll();
          this.router.navigate([APP_ROUTES.LOGIN]);
          this.toasterService.error("Token Expired");
        }

        return throwError(() => error);
      })
    );
  }
}