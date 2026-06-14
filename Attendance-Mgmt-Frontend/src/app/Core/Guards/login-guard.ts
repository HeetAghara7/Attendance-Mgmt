import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthCookieService } from '../Service/AuthCookieService';
import { UserRole } from '../../Features/Auth/Service/loginservice';
import { APP_ROUTES } from '../../Constant/ConstAppRoutes';

export const LoginGuard: CanActivateFn = () => {

  const router = inject(Router);
  const authService = inject(AuthCookieService);

  const token = authService.getAccessToken();

  const role = authService.getUserRole();

  if (token && role) {
    if (role === UserRole.Manager) {
      router.navigate([APP_ROUTES.MANAGER_DASHBOARD]);
    }
    else if (role === UserRole.Employee) {
      router.navigate([APP_ROUTES.EMPLOYEE_DASHBOARD]);
    }
    return false;
  }
  return true;
};