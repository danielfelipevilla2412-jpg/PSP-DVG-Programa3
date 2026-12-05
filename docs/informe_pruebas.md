# Test Report - PSP Programa 3

## 1. Identificación

- Proyecto: PSP-DVG-Programa3.
- Metodología: PSP1.
- Lenguaje: C# / .NET 9.
- Framework de pruebas: xUnit.
- Configuración: Release.
- Versión evaluada: b83ad3c.

## 2. Objetivo

Verificar la exactitud de los cálculos de regresión
lineal, correlación, determinación y predicción,
además de las validaciones y operaciones del programa.

## 3. Pruebas oficiales

Valor Xk utilizado: 386.

| Caso | N | Beta 0 | Beta 1 | r | r2 | Yk | Estado |
|---|---:|---:|---:|---:|---:|---:|---|
| 01 | 10 | -22.552533 | 1.727932 | 0.954497 | 0.911064 | 644.429384 | Aprobado |
| 02 | 10 | -4.038882 | 0.168127 | 0.933307 | 0.871062 | 60.858005 | Aprobado |
| 03 | 10 | -23.923888 | 1.430967 | 0.963114 | 0.927589 | 528.429352 | Aprobado |
| 04 | 10 | -4.603745 | 0.140164 | 0.948033 | 0.898767 | 49.499376 | Aprobado |

Los resultados cumplen las tolerancias establecidas.

## 4. Pruebas automatizadas

| Componente | Casos | Aprobados |
|---|---:|---:|
| LinkedListTests | 3 | 3 |
| FileReaderTests | 12 | 12 |
| RegressionServiceTests | 13 | 13 |
| OfficialTests | 4 | 4 |
| RegressionEdgeCaseTests | 5 | 5 |
| Total | 37 | 37 |

- Pruebas fallidas: 0.
- Pruebas omitidas: 0.
- Porcentaje de aprobación: 100%.

## 5. Pruebas funcionales

| ID | Escenario | Resultado observado | Estado |
|---|---|---|---|
| PF01 | Ejecutar pruebas oficiales | Cuatro resultados correctos | Aprobado |
| PF02 | Entrada manual | Beta 0 = 1, Beta 1 = 2, Yk = 13 | Aprobado |
| PF03 | Cargar archivo | Resultados equivalentes al caso oficial 01 | Aprobado |
| PF04.1 | Opción inválida | Mensaje de error y retorno al menú | Aprobado |
| PF04.2 | Datos inválidos | Rechazo de cantidades y números inválidos | Aprobado |
| PF04.3 | X constante | Regresión indefinida controlada | Aprobado |
| PF04.4 | Y constante | Predicción válida y correlación indefinida | Aprobado |
| PF04.5 | Archivo inexistente | Error controlado y retorno al menú | Aprobado |
| PF05 | Salir del programa | Código de salida 0 | Aprobado |

## 6. Compilación

- Configuración Release: exitosa.
- Errores de compilación: 0.
- Pruebas automatizadas posteriores al rediseño: 37/37.

## 7. Observaciones

- El mensaje de archivo inexistente se presenta en inglés
  e incluye la ruta absoluta.
- La evidencia de PF05 confirma el código de salida 0,
  pero no documenta el mensaje visual de despedida.
- Las pruebas oficiales también tienen cobertura automatizada;
  no deben contabilizarse nuevamente como casos independientes.
- El registro de defectos permanece pendiente de consolidación.

## 8. Conclusión

El programa satisface los escenarios funcionales evaluados
y los resultados numéricos esperados.

La aprobación de las pruebas no implica la ausencia
absoluta de defectos fuera de los escenarios evaluados.
