export interface ClienteDto {
  id: number;
  guid: string;
  nombre: string;
  correo: string;
  tarifa_mensual: number | null;
  industria_id: number | null;
}
export interface NuevoCliente {
  nombre: string;
  correo: string;
  tarifa_mensual: number | null;
}
