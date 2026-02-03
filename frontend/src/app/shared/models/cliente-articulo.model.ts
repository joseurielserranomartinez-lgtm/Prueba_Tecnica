export interface ClienteArticulo {
  iD_CLIENTE_ARTICULO: number;
  iD_CLIENTE: number;
  iD_ARTICULO: number;
  cantidad: number;
  fecha: Date;
  estatuS_VENTA: boolean;
  articulo?: string;
}
