# Sprint 05 · Verificación del selector de temas

## Alcance
Verificar el incremento del Sprint 04 en una copia que incorpore sus cambios. Añadir pruebas reproducibles y evidencia. El motor de cálculo y la implementación del selector quedan a cargo de sus sprints respectivos.

## Interfaces y datos
Usar la ventana real de Avalonia en una sesión de pruebas sin pantalla. Ejecutar los casos con datos sintéticos y conservar el historial de la sesión durante el cambio.

## Criterios de aceptación
- La ventana contiene dos opciones y abre con la apariencia original.
- El cambio modifica colores visibles y volver a la primera opción recupera los colores iniciales.
- Conserva la operación en curso, el historial y el error de división por cero al cambiar de tema.
- Una ventana nueva comienza con el tema predeterminado. Pasan las comprobaciones de operaciones existentes.

## Pruebas
Compilar en Release, ejecutar Calculator.Checks y ejecutar las comprobaciones de interfaz sobre la misma copia. Registrar sus salidas y la revisión de base.

## Entrega y reversión
Dejar las comprobaciones y su evidencia en el sprint. Si se detecta un fallo, registrar el caso y corregir el Sprint 04 antes de repetir la verificación.

## Decisiones pendientes
Ninguna.
