# Client card

Analiza la interfaz antes de programar. ¿Qué es estático, qué llega del JSON y qué se calcula?

Reglas: contar solo colaboradores activos; ocultar avatares si no hay activos; distinguir singular y plural; mostrar máximo dos roles; si no hay roles mostrar un mensaje. Usar fecha calendario local, con referencia fija 2026-12-07 en estas pruebas. Menos de 0 días: vencido; 0: vence hoy; 1–29: alerta; 30 o más: fecha normal. Si falta fecha, mostrar Sin vencimiento registrado. El ID será usado para rutas el martes. Los enlaces de la maqueta no navegan a detalles reales.

Reto: crear un componente hijo que reciba el cliente y otro que reciba nombre y apellido. No se entrega lógica Angular. Los nombres son ficticios.
