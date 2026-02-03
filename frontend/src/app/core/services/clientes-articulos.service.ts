import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ClienteArticulo } from '../../shared/models/cliente-articulo.model';

//Realiaza las peticiones correspondientes al Api Clientes Articulos


@Injectable({ providedIn: 'root' })
export class ClientesArticulosService {

  private apiUrl = `${environment.apiUrl}/api/Clientes_Articulos`;

  constructor(private http: HttpClient) {}

  getByCliente(idCliente: number, estatus: boolean) {
    return this.http.get<ClienteArticulo[]>(
      `${this.apiUrl}?id_cliente=${idCliente}&estatus=${estatus}`
    );
  }

  add(model: ClienteArticulo) {
    return this.http.post(this.apiUrl, model);
  }

  update(id:number, model: ClienteArticulo) {
    return this.http.put(`${this.apiUrl}/${model.iD_ARTICULO}`, model);
  }

  delete(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
