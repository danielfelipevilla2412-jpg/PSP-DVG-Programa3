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
