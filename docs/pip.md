# Process Improvement Proposal (PIP)

## 1. Identificación

- Proyecto: PSP-DVG-Programa3.
- Metodología: PSP1.
- Fase: Post-Mortem.

## 2. Problemas y propuestas de mejora

### PIP-01. Precisión de las estimaciones

Problema:
El tamaño planificado fue de 417 LOC y el tamaño
real fue de 522 LOC, con una desviación del 25.18%.

Propuesta:
Separar la estimación de la lógica de negocio,
la presentación y las validaciones.

Beneficio esperado:
Reducir las desviaciones de tamaño en futuros programas.

### PIP-02. Comparabilidad histórica

Problema:
Las mediciones históricas presentan diferencias
en los criterios y categorías de conteo.

Propuesta:
Aplicar el mismo estándar y herramienta de medición
a los programas anteriores y futuros.

Beneficio esperado:
Mejorar la confiabilidad de las estimaciones PROBE.

### PIP-03. Limitación del contador

Problema:
El Programa 2 contabiliza los LOC de las declaraciones
record, pero no las incluye en el listado de clases.

Propuesta:
Ampliar el análisis sintáctico para identificar records
y distinguir los diferentes tipos de C#.

Beneficio esperado:
Obtener métricas estructurales más completas.

### PIP-04. Cambios posteriores de presentación

Problema:
El rediseño de la interfaz incrementó el tamaño
del programa y requirió nuevas verificaciones.

Propuesta:
Definir y estabilizar el diseño visual antes
de finalizar la fase de codificación.

Beneficio esperado:
Reducir el retrabajo y las pruebas repetidas.

### PIP-05. Registro de tiempos

Problema:
Existen actividades posteriores cuya incorporación
al registro temporal está pendiente de verificar.

Propuesta:
Registrar el inicio, fin e interrupciones de cada
sesión efectiva de trabajo en PSP Tracker.

Beneficio esperado:
Obtener indicadores de productividad confiables.

### PIP-06. Clasificación del código

Problema:
La procedencia del código se consolidó durante
el postmortem mediante comparaciones posteriores.

Propuesta:
Registrar durante la codificación los componentes
nuevos, modificados y reutilizados.

Beneficio esperado:
Reducir el esfuerzo de clasificación durante
el postmortem y mejorar la trazabilidad.

## 3. Seguimiento

Las propuestas deberán evaluarse durante el siguiente
programa PSP para determinar su efectividad.
