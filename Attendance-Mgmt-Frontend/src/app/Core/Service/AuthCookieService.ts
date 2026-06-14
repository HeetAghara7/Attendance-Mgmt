import { Injectable, inject } from '@angular/core';
import { CookieService } from 'ngx-cookie-service';
import { UserRole } from '../../Features/Auth/Service/loginservice';
import { COOKIE_KEYS } from '../../Constant/ConstApiRoutes';

@Injectable({
  providedIn: 'root'
})
export class AuthCookieService {

  private cookieService = inject(CookieService);

  private readonly ACCESS_TOKEN = COOKIE_KEYS.ACCESS_TOKEN;

  setToken(accessToken: string): void {
    const expiryDate = new Date();
    expiryDate.setDate(expiryDate.getDate() + 1);

    this.cookieService.set(
      this.ACCESS_TOKEN,
      accessToken,
      expiryDate,
      '/',
      '',
      false,
      'Lax'
    );
  }

  getAccessToken(): string | null {
    const token = this.cookieService.get(this.ACCESS_TOKEN);
    return token && token !== 'undefined' ? token : null;
  }

  getUserRole(): string | null {
    const token = this.getAccessToken();
    if (!token) return null;

    try {
      const payloadBase64 = token.split('.')[1];
      const payloadJson = atob(payloadBase64);
      const decoded = JSON.parse(payloadJson);

      return decoded[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ] || null;

    } catch {
      return null;
    }
  }

  isAuthenticated(): boolean {
    return !!this.getAccessToken();
  }

  isEmploye(): boolean {
    return this.getUserRole() === UserRole.Employee;
  }

  isManager(): boolean {
    return this.getUserRole() === UserRole.Manager;
  }

  clearAll(): void {
    this.cookieService.delete(this.ACCESS_TOKEN, '/');
  }

  isTokenValid(): boolean {
    return this.isAuthenticated();
  }
}