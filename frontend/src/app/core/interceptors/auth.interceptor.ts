import { Injectable } from '@angular/core';
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  constructor(
    private auth: AuthService,
    private router: Router
  ) {}

  //Intercepta peticiones http
  intercept(
    req: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {

    let authReq = req;

    const token = this.auth.token;

    //Agregamos el token
    if (token) {
      authReq = req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      });
    }

    //Escuchamos la respuesta
    return next.handle(authReq).pipe(
      catchError((error: HttpErrorResponse) => {

        //No autenticado o sin permisos
        if (error.status === 401 || error.status === 403) {

          //Limpia sesion
          this.auth.logout();

          //Manda a login
          this.router.navigate(['/login']);
        }

        return throwError(() => error);
      })
    );
  }
}
