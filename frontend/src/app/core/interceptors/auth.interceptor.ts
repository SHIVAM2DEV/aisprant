import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { LanguageService } from '../services/language.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const token = auth.token();
  const language = inject(LanguageService).language();
  const headers: Record<string, string> = {
    'Accept-Language': language
  };

  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  const authRequest = request.clone({ setHeaders: headers });

  return next(authRequest).pipe(
    catchError((error) => {
      const canRefresh =
        error.status === 401 &&
        Boolean(auth.refreshToken()) &&
        !request.url.includes('/auth/login') &&
        !request.url.includes('/auth/register') &&
        !request.url.includes('/auth/refresh');

      if (!canRefresh) {
        return throwError(() => error);
      }

      return auth.refresh().pipe(
        switchMap(() =>
          next(
            request.clone({
              setHeaders: {
                ...headers,
                Authorization: `Bearer ${auth.token()}`
              }
            })
          )
        ),
        catchError((refreshError) => {
          auth.logout();
          return throwError(() => refreshError);
        })
      );
    })
  );
};
