import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthCookieService } from '../Service/AuthCookieService';
import { APP_ROUTES } from '../../Constant/ConstAppRoutes';

export const RoleGuard: CanActivateFn = (
  route: ActivatedRouteSnapshot
) => {

  const router = inject(Router);
  const authService = inject(AuthCookieService);
  const ROLES = 'roles';
  const token = authService.getAccessToken();

  if (!token) {
    return router.createUrlTree([APP_ROUTES.LOGIN]);
  }

  const userRole = authService.getUserRole();

  const allowedRoles: string[] = route.data[ROLES];

  if (userRole && allowedRoles.includes(userRole)) {
    return true;
  }

  return router.createUrlTree([APP_ROUTES.LOGIN]);
};