export interface Cliente {
  iD_CLIENTE: number;
  nombre: string;
  apellidO_P: string;
  apellidO_M?: string;
  direccion: string;
  iD_USUARIO: number;
  usuario: string;

  password?: string;
  confirmPassword?: string;
}
