# Criterios de aceptación - Programa 3

## Pruebas oficiales

Valor de predicción Xk: 386.

| Prueba | Variable X | Variable Y |
|---|---|---|
| PO-01 | Tamaño proxy estimado | LOC reales |
| PO-02 | Tamaño proxy estimado | Horas reales |
| PO-03 | LOC planificadas | LOC reales |
| PO-04 | LOC planificadas | Horas reales |

## Resultados esperados de referencia

| Prueba | Beta 0 | Beta 1 | r | r² | Yk |
|---|---:|---:|---:|---:|---:|
| PO-01 | -22.55 | 1.7279 | 0.9545 | 0.9111 | 644.429 |
| PO-02 | -4.039 | 0.1681 | 0.9333 | 0.8711 | 60.858 |
| PO-03 | -23.92 | 1.43097 | 0.9631 | 0.9276 | 528.4294 |
| PO-04 | -4.604 | 0.140164 | 0.9480 | 0.8988 | 49.4994 |

## Criterios adicionales propuestos

- CA-01: Reutilizar la lista enlazada del Programa 1.
- CA-02: Almacenar correctamente todos los pares.
- CA-03: Rechazar conjuntos con menos de dos pares.
- CA-04: Controlar valores X sin variación.
- CA-05: Identificar correlaciones matemáticamente indefinidas.
- CA-06: Rechazar datos no numéricos o no finitos.
- CA-07: Evitar cierres inesperados de la aplicación.
- CA-08: Superar las pruebas automatizadas.
- CA-09: Compilar sin errores ni advertencias.

## Precisión

Los resultados se calcularán sin redondeos intermedios.
Las tolerancias se definirán durante el diseño de pruebas,
considerando la precisión de los valores de referencia.
