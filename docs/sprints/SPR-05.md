# Sprint 05 · Verificación del selector de temas

## Base e incremento

Base Git de `origin/develop` (Sprint 03) en `8f2c63fa6f0a2d7f1d91d69a954a9c0d12f81be0`. La copia de trabajo ya incluía el Sprint 04 de la ejecución `e543e3dd1bc645c9ae08e128d64cf536`, con la especificación en revisión 4 y sin un commit propio. El SHA-256 de `MainWindow.cs` antes y después fue `d65ab354caf9946afe4e5c836c59392f334869045ff5b919989050503a0802af`.

El Sprint 05 (especificación aprobada, revisión 1) añade seis comprobaciones en `tests/Calculator.UiChecks` y un paso de CI para futuros PR. Conserva la ventana, el motor, el historial en memoria y los documentos del Sprint 04.

## Ejecución local del 14 de diciembre de 2026

Los tres comandos se ejecutaron desde la raíz de la misma copia con .NET SDK 10.0.116 y terminaron con código 0. Se muestran las líneas de resultado.

```console
$ dotnet build src/Calculadora.Desktop/Calculadora.Desktop.csproj --configuration Release -p:NuGetAudit=false
Build succeeded.
    0 Warning(s)
    0 Error(s)

$ dotnet run --project tests/Calculator.Checks --configuration Release -p:NuGetAudit=false
17 comprobaciones correctas.

$ dotnet run --project tests/Calculator.UiChecks --configuration Release -p:NuGetAudit=false
6 comprobaciones de interfaz correctas.
```

## Evidencia de interfaz

Avalonia Headless 12.1.4 abrió la ventana real con cultura `es-ES` y datos sintéticos.

1. El selector tenía dos opciones y arrancó en el índice 0 (Actual).
2. La suma `2,5 + 1` mostró `3,5` y dejó una entrada en el historial.
3. Al elegir Alternativo después de pulsar `4 +`, cambiaron los colores y se conservó el contenido del historial.
4. Al pulsar `2 =`, el visor mostró `6` y el historial llegó a dos entradas.
5. Tras `8 ÷ 0`, volver a Actual restauró los colores iniciales y conservó el mensaje de error visible y el historial previo al cambio.
6. Una segunda ventana se creó con el índice 0.

## Verificación complementaria y límites

La comparación del código con la base confirmó que Actual conserva los cinco colores originales del visor, la expresión, el resultado y la tecla igual. La prueba automática compara en conjunto los valores de color leídos de los controles. No valida cada color por separado ni captura píxeles.

En una variante temporal fuera del repositorio se introdujo `4,5 +`, se cambió a Alternativo y se completó la suma con `2 =`. También se cerró la ventana en Alternativo y se mostró otra en el mismo proceso. El comando `dotnet run --project "$tempdir/Extra.csproj" --configuration Release -p:NuGetAudit=false` terminó con código 0 y mostró `4,5 + 2 = 6,5 y reapertura tras cerrar en Alternativo correctas.`

La variante temporal queda fuera de CI. Las seis comprobaciones permanentes terminan el cálculo decimal antes del cambio y crean la segunda ventana tras volver a Actual. No se verificó un reinicio del proceso, la interacción física con el escritorio ni la ejecución remota de CI.
