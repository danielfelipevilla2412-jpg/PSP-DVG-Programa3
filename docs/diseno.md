# Diseño de software - Programa 3

## 1. Arquitectura

Aplicación de consola desarrollada en C# y .NET 9,
organizada mediante separación de responsabilidades.

## 2. Componentes

| Componente | Responsabilidad |
|---|---|
| Program | Coordinar el flujo de ejecución. |
| ConsoleUI | Gestionar entradas y presentación. |
| FileReader | Leer y validar archivos de pares. |
| LinkedList<T> | Almacenar y recorrer elementos. |
| Node<T> | Representar los nodos de la lista. |
| DataPair | Representar un par X, Y. |
| RegressionResult | Almacenar resultados estadísticos. |
| RegressionService | Calcular regresión y correlación. |

## 3. Reutilización

Se conservará la implementación genérica de la lista
enlazada y sus nodos del Programa 1.

Se adaptarán el lector de archivos, la interfaz
de consola y el flujo principal.

## 4. Algoritmo

1. Validar la cantidad de pares y sus valores.
2. Calcular las medias de X e Y.
3. Calcular las sumas centradas Sxx, Syy y Sxy.
4. Calcular Beta 1 = Sxy / Sxx.
5. Calcular Beta 0 = mediaY - Beta1 * mediaX.
6. Calcular r = Sxy / sqrt(Sxx * Syy).
7. Calcular r2 = r * r.
8. Calcular Yk = Beta0 + Beta1 * Xk.
9. Presentar los resultados.

## 5. Validaciones

- Mínimo dos pares de datos.
- Valores numéricos finitos.
- Rechazar regresión cuando Sxx sea cero.
- Informar correlación indefinida cuando Syy sea cero.
- Controlar errores de lectura de archivos.
- Controlar opciones incorrectas del menú.
- Evitar redondeos intermedios.

## 6. Formato de entrada

Archivos de texto con un par por línea.
Separador: punto y coma.
Separador decimal: punto.

Ejemplo:

130;186
650;699
99;132

## 7. Interfaz

Identidad visual roja y blanca.

PSP_03 - REGRESSION ENGINE

[01] Ejecutar pruebas oficiales.
[02] Ingresar pares manualmente.
[03] Cargar datos desde archivo.
[00] Salir.

No utilizar Console.Clear().
Permitir salida sin colores cuando sea necesario.

## 8. Estrategia de pruebas

- Cuatro conjuntos oficiales del Assignment Kit.
- Pruebas unitarias de regresión y correlación.
- Pruebas de lista enlazada.
- Pruebas de lectura y validación.
- Pruebas funcionales de consola.

## 9. Complejidad

Tiempo de cálculo: O(n).
Memoria de la lista enlazada: O(n).
Memoria auxiliar del algoritmo: O(1).

## 10. Asistencia

Diseño preliminar elaborado con asistencia de IA,
sujeto a revisión y validación por el aprendiz.
