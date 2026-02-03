import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Usuario } from '../../shared/models/usuario.model';

//Realiaza las peticiones correspondientes al Api Usuarios

@Injectable({ providedIn: 'root' })
export class UsuariosService {

  private apiUrl = `${environment.apiUrl}/api/Usuarios`;

  constructor(private http: HttpClient) {}

  updatePassword(usuario: Usuario) {
    return this.http.put(`${this.apiUrl}/${usuario.iD_USUARIO}`, usuario);
  }
}
