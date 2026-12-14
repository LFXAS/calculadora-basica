# Sprint 04 · Temas en la calculadora Avalonia

## Base e incremento

La base de develop es `8f2c63fa6f0a2d7f1d91d69a954a9c0d12f81be0`. Se conservan la ventana Avalonia, el teclado, el motor KeypadSession y el historial en memoria.

Según la especificación aprobada en su revisión 4, MainWindow incorpora el selector accesible «Tema». La opción inicial «Actual» mantiene la paleta original. «Alternativo» aplica un fondo lavanda al visor, texto oscuro y una tecla «=» violeta con texto blanco. Volver a «Actual» restaura los cinco colores originales. La selección dura hasta cerrar la ventana.

## Verificación local

- `dotnet build src/Calculadora.Desktop -c Release` compiló sin errores ni advertencias.
- `dotnet run --project tests/Calculator.Checks -c Release` superó las 17 comprobaciones de regresión.
- En una ventana de Avalonia Headless se verificaron el nombre accesible, el orden de las opciones y la selección inicial. Se cambió de Actual a Alternativo y de vuelta durante la entrada de 7 + 2, tras obtener 9 y al dividir por cero. Se conservaron la expresión, la entrada, el resultado, el historial y el mensaje de error correspondiente.

La comprobación de ventana fue temporal. El Sprint 05 incorporará la prueba independiente de interfaz.
