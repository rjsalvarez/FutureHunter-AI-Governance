# Compile Policy

Versión: 1.0.0

Future Hunter Trading Lab

---

# Objetivo

Regular cualquier proceso de compilación ejecutado por agentes IA o MCP.

---

# Principio General

Ninguna compilación debe realizarse de forma silenciosa.

Toda compilación debe ser:

- Informada
- Registrada
- Auditable

---

# Flujo Obligatorio

## Paso 1

Anunciar la acción

Ejemplo:

Acción:
Compilar indicador

Archivo:
RenkoStructureLevel.cs

Motivo:
Validar cambios realizados

Resultado esperado:
Compilación exitosa

---

## Paso 2

Validar autorización

Si la compilación fue solicitada explícitamente:

APROBADA

Si la compilación forma parte de un flujo automatizado:

Solicitar aprobación.

---

## Paso 3

Ejecutar compilación

Registrar:

- Fecha
- Hora
- Usuario
- Herramienta utilizada

---

## Paso 4

Capturar resultado

Resultado:

- Success
- Warning
- Error

Registrar:

- Número de errores
- Número de advertencias

---

## Paso 5

Presentar informe

Ejemplo:

Compilación completada.

Errores:
0

Warnings:
1

Estado:
SUCCESS

---

# Prohibiciones

No ocultar errores.

No ocultar advertencias.

No presentar compilaciones fallidas como exitosas.

---

# Auditoría

Toda compilación deberá generar un registro auditable.
