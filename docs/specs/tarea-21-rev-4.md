# Sprint 04 · Temas en la calculadora Avalonia

## Alcance
Partir de la calculadora C#/.NET 10 y Avalonia de los sprints 02 y 03. Añadir un selector de dos apariencias a la ventana existente. La apariencia actual es la predeterminada; la alternativa cambia los colores de forma visible. La selección dura la sesión.

## Interfaces y datos
Selector accesible con etiqueta Tema. El cambio se aplica en la ventana abierta sin reconstruir la sesión de cálculo. No se añade almacenamiento, API ni consola.

## Criterios de aceptación
- Abrir muestra la apariencia actual. Elegir el tema alternativo modifica los colores del visor y de elementos visibles. Volver al tema actual recupera los colores iniciales.
- Cambiar de tema mantiene la entrada, resultado, historial y errores de la sesión.
- Las teclas, operaciones, decimales y funciones del Sprint 03 conservan su comportamiento.

## Pruebas
Compilar la aplicación, repetir las 17 comprobaciones existentes y probar los dos cambios de tema en la ventana. El Sprint 05 registrará la verificación independiente.

## Entrega y reversión
Probar una copia del avance sobre develop. Revertir solo los cambios de la vista si hay una regresión, conservando el motor.

## Decisiones pendientes
Ninguna.
