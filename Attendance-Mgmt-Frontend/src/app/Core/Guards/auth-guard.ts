import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthCookieService } from '../Service/AuthCookieService';
import { APP_ROUTES } from '../../Constant/ConstAppRoutes';
const JWT_SEPARATOR = '.';
const JWT_PARTS_COUNT = 3;
export const AuthGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const authService = inject(AuthCookieService);

  const token = authService.getAccessToken();

  if (!token) {
    return router.createUrlTree([APP_ROUTES.LOGIN], {
      queryParams: {
        returnUrl: state.url,
      },
    });
  }

  if (!isValidJwt(token)) {
    authService.clearAll();
    return router.createUrlTree([APP_ROUTES.LOGIN]);
  }

  return true;
};

function isValidJwt(token: string): boolean {
  try {
    const parts = token.split(JWT_SEPARATOR);
    return parts.length === JWT_PARTS_COUNT;
  } catch {
    return false;
  }
}
