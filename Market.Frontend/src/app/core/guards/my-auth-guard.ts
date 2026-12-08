// src/app/core/guards/my-auth-guard.ts
import { inject } from '@angular/core';
import { CanActivateFn, ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { CurrentUserService } from '../services/auth/current-user.service';
import { CompanyRole } from '../../api-services/companies/companies-api.model';

/**
 * Guard za rute koje traže prijavu i/ili ulogu.
 *
 * Pravila se zadaju u ruti preko helpera myAuthData():
 *   {
 *     path: 'admin',
 *     canActivate: [myAuthGuard],
 *     data: myAuthData({ requireAuth: true, requireAdmin: true }),
 *     ...
 *   }
 *
 * The guard can also be placed on a single child route (e.g. one public page that requires login).
 *
 * Neprijavljen korisnik ide na /auth/login?returnUrl=<tražena adresa>, a login ga poslije
 * vrati tamo (samo na putanju unutar aplikacije – vidi core/services/auth/return-url.ts).
 *
 * Napomena: guard samo štiti UI (navigaciju). Pravu zaštitu podataka radi backend
 * ([Authorize] / policy) – frontend se uvijek može zaobići.
 */
export const myAuthGuard: CanActivateFn = (
  route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot
) => {
  const auth = inject(AuthFacadeService);
  const currentUser = inject(CurrentUserService);
  const router = inject(Router);

  // myAuthData() pakuje pravila pod ključ "auth"
  const authData = (route.data['auth'] ?? {}) as MyAuthRouteData;

  const requireAdmin = authData.requireAdmin === true;
  const companyRoles = authData.companyRoles ?? [];
  const requireCompany = authData.requireCompany === true || companyRoles.length > 0;
  // requiring a role also requires login
  const requireAuth = authData.requireAuth === true || requireAdmin || requireCompany;

  // Ako ne traži auth → pusti (javne rute)
  if (!requireAuth) {
    return true;
  }

  // 1) user nije logiran ili mu je sesija istekla → login, uz adresu na koju se vraća
  const user = currentUser.snapshot;
  if (!user || !auth.hasValidSession()) {
    return router.createUrlTree(['/auth/login'], { queryParams: { returnUrl: state.url } });
  }

  // 2) role check – ako user nema traženu ulogu → njegova početna ruta
  if (requireAdmin && !user.isAdmin) {
    return router.createUrlTree([currentUser.getDefaultRoute()]);
  }

  // 3) company: an active company, and one of the roles if they are listed (role from the token;
  //    the API checks the membership again in the database)
  if (requireCompany && user.companyId == null) {
    return router.createUrlTree([currentUser.getDefaultRoute()]);
  }
  if (companyRoles.length > 0 && (user.companyRole == null || !companyRoles.includes(user.companyRole))) {
    return router.createUrlTree(['/company']);
  }

  return true;
};

export interface MyAuthRouteData {
  requireAuth?: boolean;
  requireAdmin?: boolean;
  /** user must have an active company (any role) */
  requireCompany?: boolean;
  /** user's role in the active company must be one of these (implies requireCompany) */
  companyRoles?: CompanyRole[];
}

export function myAuthData(data: MyAuthRouteData): { auth: MyAuthRouteData } {
  return { auth: data };
}
