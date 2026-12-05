# Diseño de pruebas - Programa 3

## Pruebas oficiales

- PO-01: Proxy estimado vs. LOC reales.
- PO-02: Proxy estimado vs. horas reales.
- PO-03: LOC planificadas vs. LOC reales.
- PO-04: LOC planificadas vs. horas reales.

Valor Xk: 386.

## Pruebas unitarias

- PU-01: Correlación positiva perfecta.
- PU-02: Correlación negativa perfecta.
- PU-03: Correlación nula.
- PU-04: Lista vacía.
- PU-05: Un único par.
- PU-06: Valores X constantes.
- PU-07: Valores Y constantes.
- PU-08: Valores no finitos.
- PU-09: Inserción y recorrido de pares.
- PU-10: Lectura de archivo válido.
- PU-11: Archivo inexistente.
- PU-12: Archivo con formato incorrecto.

## Pruebas funcionales

- PF-01: Ejecutar pruebas oficiales desde el menú.
- PF-02: Ingresar pares manualmente.
- PF-03: Cargar datos desde archivo.
- PF-04: Introducir una opción incorrecta.
- PF-05: Salir correctamente del sistema.

## Precisión numérica

Para resultados matemáticos exactos se propone
una tolerancia absoluta de 0.000000001.

Para las pruebas oficiales se verificará la
precisión de los valores publicados y se
documentarán las diferencias por redondeo.

## Herramientas

- xUnit.
- dotnet test.
- Pruebas manuales de consola.

## Estado

Pruebas ejecutadas. Se aprobaron 37 pruebas automatizadas y 9 grupos funcionales. Consultar [informe de pruebas](informe_pruebas.md).
