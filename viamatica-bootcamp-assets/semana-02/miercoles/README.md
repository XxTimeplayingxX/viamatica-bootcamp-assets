# Miércoles 16 · RxJS y Signals

Objetivo: entender flujos de eventos y estado derivado. Repaso 20 min; investigación 15; Observable y operadores 35; Lab 01 25; Lab 02 30; descanso 15; Lab 03 40; Lab 04 y Home 45; cierre 15 = 240.

- [Lab 01 · Emisiones y operadores](./emisiones/README.md): Emite 0 a 5 cada segundo, filtra pares, multiplícalos por 10 y muestra el historial. Inicia y detén sin duplicar intervalos.
- [Lab 02 · debounceTime y distinctUntilChanged](./buscador/README.md): Construye una búsqueda local de clientes. Espera 400 ms después de escribir, normaliza el texto y evita emisiones consecutivas iguales. Muestra el resultado y cuántas búsquedas fueron procesadas.
- [Lab 03 · switchMap y API](./switchmap/README.md): Busca un cliente por ID con debounceTime y switchMap. Cambia rápidamente el ID y observa Network. Muestra errores, no finalices el flujo al fallar una consulta. Usa el JWT propio de Postman.
- [Lab 04 · Signals y paginación](./paginacion/README.md): Utiliza signal para estado y búsqueda; computed para filtrar, contar y paginar. Reinicia página al cambiar filtro. Reutiliza el Grid con los datos locales del lunes.

Postman: comprueba GET por ID antes de switchMap. Cambia el ID rápidamente y observa Network. Los datos de Home reactivo son locales para separar filtrado de HTTP. Nunca publiques JWT.