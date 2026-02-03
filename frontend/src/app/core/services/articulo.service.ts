import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Articulo } from '../../shared/models/articulo.model';

 //Realiaza las peticiones correspondientes al Api Articulos

@Injectable({ providedIn: 'root' })
export class ArticuloService {

  private apiUrl = `${environment.apiUrl}/api/Articulos`;

  constructor(private http: HttpClient) {}  

  getAll() {
    return this.http.get<Articulo[]>(this.apiUrl);
  }

  create(data: Articulo) {
    return this.http.post(this.apiUrl, data);
  }

  update(id: number, data: Articulo) {
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
