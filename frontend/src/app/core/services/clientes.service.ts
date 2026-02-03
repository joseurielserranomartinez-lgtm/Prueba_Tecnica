import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Cliente } from '../../shared/models/cliente.model';
import { Observable } from 'rxjs';

//Realiaza las peticiones correspondientes al Api Clientes

@Injectable({ providedIn: 'root' })
export class ClientesService {

  private apiUrl = `${environment.apiUrl}/api/Clientes`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>(this.apiUrl);
  }

  getById(id: number): Observable<Cliente> {
    return this.http.get<Cliente>(`${this.apiUrl}/${id}`);
  }

  create(cliente: Cliente): Observable<any> {
    return this.http.post(this.apiUrl, cliente);
  }

  update(id: number, cliente: Cliente): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, cliente);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
