# CompiladorJD

Compilador con interfaz gráfica (Windows Forms, C#) para un lenguaje educativo en español, desarrollado para la materia de Compiladores. Realiza análisis léxico, sintáctico y semántico sobre el código fuente.

## Características

- **Léxico:** autómata finito determinista (AFD) para reconocer identificadores, números (enteros, reales, notación científica), cadenas, comentarios de línea y multilínea, palabras reservadas y símbolos.
- **Sintáctico:** analizador descendente recursivo (LL) que valida la gramática del lenguaje.
- **Semántico:** verificación de tipos y tabla de símbolos integrada directamente en el analizador sintáctico (sin un árbol de sintaxis intermedio).
- Editor con numeración de líneas y detección de errores con línea exacta.
- Visualización en tiempo real de la tabla de tokens y de la tabla de símbolos.

## Cómo usar

1. Escribe el código en el editor, o usa **Abrir** para cargar un archivo `.txt`.
2. Presiona **Analizar**.
3. Si hay un error (léxico, sintáctico o semántico), se muestra con su línea exacta.
4. Si todo es correcto, se llenan la tabla de **Tokens** y la tabla de **Semántica**.

## Análisis Semántico

El análisis semántico está **dirigido por la sintaxis**: no se construye un árbol aparte, sino que cada regla gramatical consulta o actualiza la tabla de símbolos en el mismo momento en que se reconoce.

### Tabla de símbolos

| Elemento | Qué guarda |
|---|---|
| `Simbolo` | nombre, tipo, línea, si es arreglo y sus dimensiones |
| `FuncionSimbolo` | nombre, tipo de retorno, línea, parámetros y sus propias variables locales (`Locales`) |
| `tablaSimbolos` | variables globales |
| `tablaFunciones` | todas las funciones declaradas |
| `tablaLocal` | apunta a las `Locales` de la función que se está analizando (o `null` si estamos en ámbito global) |

La resolución de ámbitos busca primero en `tablaLocal` y, si no está, en `tablaSimbolos`.

### Reglas semánticas implementadas

| Regla | Dónde se aplica | Qué evita |
|---|---|---|
| No redeclaración | `DeclararSimbolo` / `DeclararSimboloLocal` | declarar el mismo identificador dos veces en el mismo ámbito |
| Uso antes de declarar | `ObtenerSimbolo` | usar una variable/función no declarada |
| Compatibilidad de tipos en asignación | `TiposCompatiblesAsignacion` | asignar un valor de tipo incompatible (solo se permite `entero → real`) |
| Tipos en operadores | `EsNumerico`, `TipoNumericoResultante` | usar `Or`/`And`/`Not` con operandos no lógicos, u operadores aritméticos/relacionales con operandos no numéricos |
| Validación de funciones | `ObtenerFuncion`, `ValidarParametro` | llamar funciones no declaradas, con número o tipo de argumentos incorrecto |
| Arreglos | `LeerDimensionesArreglo`, `LeerIndicesArreglo` | declarar arreglos de más de 2 dimensiones, tamaños inválidos, o acceder con el número incorrecto de índices |

### Ejemplos de errores semánticos detectados

```
entero x;
entero x;              // -> "El identificador 'x' ya fue declarado."
```

```
inicio
    escribir(y);        // -> "El identificador 'y' no ha sido declarado."
fin
```
