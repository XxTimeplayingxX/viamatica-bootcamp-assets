export interface ColaboradorDto {
  id: number;
  nombre: string;
  apellido: string;
  correo: string;
  is_active: boolean;
  catalogo_detalle: { principal_value: string } | null;
}
