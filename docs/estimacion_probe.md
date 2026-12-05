# Estimación PROBE - Programa 3

## Datos históricos

| Indicador | Programa 1 | Programa 2 |
|---|---:|---:|
| LOC reales preliminares | 407 | 444 |
| LOC planificadas | No disponible | 420 |
| Tiempo real (min) | 181 | 237 |

## Estimación conceptual

| Componente | LOC nuevas estimadas |
|---|---:|
| DataPair | 10 |
| RegressionResult | 15 |
| RegressionService | 90 |
| FileReader | 65 |
| ConsoleUI | 85 |
| Program | 85 |
| Total | 350 |

## Estimación de tamaño - PROBE 4C

- Beta 0: 0.
- Beta 1: 444 / 420 = 1.057143.
- LOC nuevas ajustadas: 370.
- LOC reutilizadas sin cambios: 45.
- LOC modificadas: 2.
- LOC añadidas y modificadas: 372.
- Tamaño total estimado: 417 LOC.

## Estimación de tiempo - PROBE 5C

- Beta 0: 0.
- Beta 1: 237 / 420 = 0.564286 min/LOC.
- Tiempo estimado: 210 minutos.
- Margen de planificación: 30 minutos.
- Tiempo planificado: 240 minutos.

## Limitaciones

No existen tres observaciones históricas suficientes
para aplicar los métodos A o B.

Los cálculos utilizan los datos disponibles del
Programa 2 y los tamaños históricos preliminares.

Las estimaciones deberán contrastarse con las
mediciones reales durante el postmortem.

## Evaluación de resultados - Postmortem

| Indicador | Plan | Real | Desviación |
|---|---:|---:|---:|
| LOC nuevas | 370 | 475 | +28.38% |
| LOC modificadas | 2 | 2 | 0% |
| LOC reutilizadas | 45 | 45 | 0% |
| LOC añadidas y modificadas | 372 | 477 | +28.23% |
| LOC totales | 417 | 522 | +25.18% |
| Tiempo registrado (min) | 240 | 244 | +1.67% |
| Productividad (LOC/h) | 93 | 117.30 | +26.12% |

### Análisis de desviaciones

- El tamaño real superó la estimación en 105 LOC.
- La principal desviación se presentó en ConsoleUI,
  debido a la ampliación y rediseño de la interfaz.
- Se reutilizaron 45 LOC sin cambios del Programa 1.
- Se modificaron 2 LOC correspondientes a namespaces.
- Se contabilizaron 323 LOC de pruebas por separado.
- El conteo se realizó mediante PSP-DVG-Programa2.
- La clasificación del código se basó en su procedencia
  reportada y las comparaciones entre programas.
- Los indicadores temporales son provisionales hasta
  finalizar la consolidación del registro de tiempos.
- Los datos históricos utilizados en PROBE C presentan
  limitaciones de comparabilidad.
