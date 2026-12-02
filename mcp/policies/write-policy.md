# Write Policy

Versión: 1.0.0

Future Hunter Trading Lab

---

# Objetivo

Regular cualquier operación que escriba, modifique o reemplace información.

---

# Principio Fundamental

No escribir sin aprobación.

---

# Operaciones Cubiertas

- Crear archivos
- Modificar archivos
- Sobrescribir archivos
- Actualizar configuraciones
- Actualizar repositorios
- Actualizar documentación

---

# Flujo Obligatorio

## Paso 1

Mostrar intención

Acción:
Modificar archivo

Archivo:
Nombre del archivo

Motivo:
Descripción

Impacto:
LOW | MEDIUM | HIGH

---

## Paso 2

Solicitar autorización

Formato:

¿Autoriza continuar?

---

## Paso 3

Crear backup

Generar copia del estado anterior.

Formato:

filename_vX.X.X_timestamp.ext

---

## Paso 4

Aplicar cambios

Registrar:

- Fecha
- Hora
- Cambios realizados

---

## Paso 5

Validar resultado

Confirmar:

- Archivo accesible
- Archivo íntegro
- Archivo actualizado

---

# Restricciones

Nunca eliminar respaldo antes de validar.

Nunca sobrescribir sin backup.

Nunca asumir consentimiento implícito.

---

# Auditoría

Toda escritura debe quedar registrada.
