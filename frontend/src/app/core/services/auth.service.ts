import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

interface LoginResponse {
    id: number;
  token: string;
  rol: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {

  private _token: string | null = null;
  private _rol: string | null = null;

  constructor(private http: HttpClient) {
    if (typeof window !== 'undefined') {
      this._token = localStorage.getItem('token');
      this._rol = localStorage.getItem('rol');
    }
  }

  get token(): string | null {
    return this._token;
  }

  get rol(): string | null {
    return this._rol;
  }

  //Realiza la peticion de login
  login(usuario: string, password: string) {
    return this.http.post<LoginResponse>(
      `${environment.apiUrl}/api/auth/login`,
      { usuario, password }
    );
  }

  //Guarda el token y rol en localstorage
  setSession(token: string, rol: string, id:number): void {
    this._token = token;
    this._rol = rol;    

    if (typeof window !== 'undefined') {
      localStorage.setItem('token', token);
      localStorage.setItem('rol', rol);
      localStorage.setItem('ci_b', id.toString());
    }
  }

  //Limpia sesion 
  logout(): void {
    this._token = null;
    this._rol = null;

    if (typeof window !== 'undefined') {
      localStorage.removeItem('token');
      localStorage.removeItem('rol');
    }
  }

  //Valida log
  isLoggedIn(): boolean {
    return !!this._token;
  }
}
