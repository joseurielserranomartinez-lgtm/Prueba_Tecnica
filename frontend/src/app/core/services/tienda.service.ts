import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Tienda } from '../../shared/models/tienda.model';

@Injectable({ providedIn: 'root' })
export class TiendaService {

  private apiUrl = `${environment.apiUrl}/api/Tienda`;

  constructor(private http: HttpClient) {}

  //Realiaza las peticiones correspondientes al Api Tienda
   
  getAll() {
    return this.http.get<Tienda[]>(this.apiUrl);
  }

  create(data: Tienda) {
    return this.http.post(this.apiUrl, data);
  }

  update(id: number, data: Tienda) {
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
