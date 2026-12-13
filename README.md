# CompiladorJD

Compilador con interfaz gráfica (Windows Forms, C#) para un lenguaje educativo en español, desarrollado para la materia de Compiladores. Ejecuta las cuatro fases de compilación sobre el código fuente: **análisis léxico**, **análisis sintáctico**, **análisis semántico** y **generación de código intermedio en notación polaca (Polish)**.

## Características

- **Léxico:** autómata finito determinista (AFD de 22 estados × 20 columnas) para reconocer identificadores, números (enteros, reales y notación científica), cadenas delimitadas por `¡...!`, comentarios de línea (`#`) y multilínea (`##...##`), palabras reservadas y operadores.
- **Sintáctico:** analizador descendente recursivo (LL) que valida la estructura gramatical del programa, expresiones, arreglos, funciones y estructuras de control.
- **Semántico:** análisis dirigido por la sintaxis con doble pasada para firmas de funciones (soporta llamadas adelantadas y recursividad), resolución de ámbitos locales/globales y generación de tabla de símbolos con direcciones indexadas.
- **Código Intermedio (Polish):** traducción a notación postfija (`GeneradorPolaco`) con resolución automática de saltos condicionales, saltos incondicionales, llamadas a subrutinas e indexación de arreglos 1D y 2D.
- Editor con numeración de líneas y reporte detallado de errores con número de línea exacto.
- Visualización en tiempo real de las tablas de **Tokens**, **Semántica (Tabla de Símbolos)** y **Polish**.

## Cómo usar

1. Escribe el código en el editor, o usa **Abrir** para cargar un archivo `.txt`.
2. Presiona **Analizar**.
3. Si existe algún error (léxico, sintáctico o semántico), se muestra el mensaje descriptivo con su línea exacta.
4. Si la compilación es exitosa, se llenan automáticamente las pestañas/tablas de **Tokens**, **Semántica** y **Polish**.

## Sintaxis rápida del lenguaje

```text
Proyecto Ejemplo;

entero resultado;

funcion entero sumar(entero a; entero b)
inicio
    regresa a + b;
fin

inicio
    # Comentario de una línea
    resultado = sumar(10, 20);
    escribir(¡Resultado: !, resultado);
fin
```

## Análisis Semántico

El análisis semántico está **dirigido por la sintaxis**: cada regla gramatical consulta o actualiza la tabla de símbolos conforme se reconoce, ejecutando previamente una pasada inicial (`RecolectarFirmasFunciones`) para registrar todas las funciones del programa.

### Tabla de símbolos

| Elemento | Qué guarda |
|---|---|
| `Simbolo` | `IndiceTS` (`#`), nombre, tipo, línea, valor (si aplica), bandera de arreglo (`EsArreglo`) y dimensiones |
| `FuncionSimbolo` | `IndiceTS` (`#`), nombre, tipo de retorno (`entero`, `real`, `cadena`, `logico`, `vacia`), línea, parámetros y sus variables locales (`Locales`) |
| `tablaSimbolos` | variables globales |
| `tablaFunciones` | todas las funciones declaradas |
| `tablaLocal` | apunta a las `Locales` de la función activa (o `null` en ámbito global) |

La resolución de ámbitos (`ObtenerSimbolo`) busca primero en `tablaLocal` y, si no existe, en `tablaSimbolos`.

### Reglas semánticas implementadas

| Regla | Dónde se aplica | Qué valida / evita |
|---|---|---|
| No redeclaración | `DeclararSimbolo`, `DeclararSimboloLocal` | Impide declarar identificadores o funciones duplicadas en el mismo ámbito |
| Uso antes de declarar | `ObtenerSimbolo`, `ObtenerFuncion` | Evita usar variables o funciones no declaradas |
| Compatibilidad de tipos | `TiposCompatiblesAsignacion` | Exige tipos compatibles en asignaciones e inicializaciones (admite compatibilidad numérica entre `entero` y `real`) |
| Tipos en operadores | `EsNumerico`, `TipoNumericoResultante` | Exige operandos `logico` en `And`/`Or`/`Not` y operandos numéricos en operadores aritméticos y relacionales |
| Funciones y retorno | `LlamadaFuncion`, `Regresa` | Valida número, tipo y dimensiones de argumentos; exige `regresa` compatible en funciones no `vacia` |
| Arreglos (1D y 2D) | `LeerDimensionesArreglo`, `LeerIndicesArreglo` | Limita a máximo 2 dimensiones, valida tamaños enteros positivos, inicialización con `{}` e índices dentro de rango |
| Control de flujo | `While`, `DoWhile`, `Romper` | Exige condición `logico` en ciclos y restringe `romper` al interior de un ciclo activo |

## Código Intermedio (Notación Polaca / Polish)

El generador traduce las instrucciones ejecutables a una lista secuencial de objetos `NodoPolaco` (las declaraciones solo alimentan la Tabla de Símbolos).

| Columna | Descripción |
|---|---|
| `Pos` | Posición secuencial de la instrucción en el Polish (`1, 2, 3...`) |
| `Código / Operando` | Identificador, literal, operador o mnemónico de control |
| `Destino/Pos` | Índice `#` en la Tabla de Símbolos (para variables) o posición destino en el Polish (para saltos y llamadas) |
| `Dir.Memoria` | `True` si referencia una dirección de la Tabla de Símbolos; `False` en caso contrario |

### Instrucciones especiales del Polish

| Mnemónico | Función |
|---|---|
| `JMP` / `JEQZ` | Salto incondicional (`-3` indica retorno de función) y salto condicional si el tope de pila es falso (`0`) |
| `CALL f(n)` | Invoca la función `f` con `n` argumentos saltando a su dirección inicial |
| `INDEX_1D` / `INDEX_2D` | Calcula la dirección efectiva de acceso en arreglos de 1 y 2 dimensiones |
| `u-` | Negación aritmética unaria |
| `leer` / `escribir` | Operaciones de entrada y salida estándar |
| `regresa` / `llamada` | Retorno de valor en función y descarte de retorno en llamadas como sentencia |
| `FIN` | Marca el fin de ejecución del bloque principal |

## Ejemplos de errores detectados

```text
entero x;
entero x;              # -> Error semántico: El identificador 'x' ya fue declarado.
```

```text
inicio
    escribir(y);       # -> Error semántico: El identificador 'y' no ha sido declarado.
fin
```
