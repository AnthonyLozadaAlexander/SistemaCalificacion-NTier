# Práctica: CRUD de Estudiantes con arquitectura N-Tier

**Lenguaje:** C# · **Interfaz:** Windows Forms · **Persistencia:** `List<Estudiante>` en memoria

---

## 1. Objetivo general

Implementar una aplicación de escritorio que permita **Crear, Listar, Modificar y Eliminar**
estudiantes, aplicando correctamente la separación en capas (N-Tier) y usando una lista
en memoria como estructura de datos.

## 2. Objetivos específicos

Al finalizar, el estudiante será capaz de:

1. Diferenciar una **capa** de una **carpeta**.
2. Explicar la responsabilidad de cada una de las cuatro capas.
3. Definir una entidad con `Id`, `Nombre` y `Nota`.
4. Implementar un repositorio en memoria con `List<T>` respetando el encapsulamiento.
5. Centralizar las validaciones en la capa de negocios.
6. Conectar un formulario WinForms con la capa de negocios sin saltarse capas.

## 3. Contexto

La universidad necesita gestionar una lista pequeña de estudiantes durante la práctica.
No se usa base de datos: la información existe mientras la aplicación está abierta.
Eso permite concentrarse en lo importante de esta práctica: **la arquitectura**.

## 4. Arquitectura de 4 capas

```text
Presentación (WinForms)  ──►  Negocios  ──►  Datos  ──►  Entidades
```

| Capa | Proyecto | Responsabilidad |
|---|---|---|
| Entidades | `Entidades` | Representar al estudiante. Sin lógica. |
| Datos | `Datos` | Guardar, buscar, actualizar y borrar en `List<Estudiante>`. |
| Negocios | `Negocios` | Validar reglas y orquestar las operaciones. |
| Presentación | `Estudiantes` | Mostrar datos, capturar acciones y mensajes. |

### Regla de dependencias

Las flechas apuntan **hacia abajo**. Nunca al revés.

| Proyecto | Puede referenciar | NO puede referenciar |
|---|---|---|
| `Entidades` | nada | todos los demás |
| `Datos` | `Entidades` | `Negocios`, UI |
| `Negocios` | `Datos`, `Entidades` | UI |
| `Estudiantes` (UI) | `Negocios`, `Entidades` | nadie lo referencia |

> **Concepto clave:** una *capa* se delimita con un **proyecto**, no con una carpeta.
> Una carpeta es solo un organizador: C# compila según el `namespace`, no según la ruta.
> El proyecto `Estudiantes` **es** la capa de presentación; la carpeta `Presentacion/`
> solo agrupa los formularios dentro de él.

## 5. Jerarquía de la solución

```text
NTier/
├─ NTier.slnx
├─ Entidades/
│  ├─ Entidades.csproj
│  └─ Estudiante.cs              → Id, Nombre, Nota
├─ Datos/
│  ├─ Datos.csproj               → referencia a Entidades
│  └─ EstudianteDatos.cs         → List<Estudiante> + contador de Id
├─ Negocios/
│  ├─ Negocios.csproj            → referencia a Datos y Entidades
│  └─ EstudianteNegocio.cs       → validaciones
└─ Estudiantes/                   → proyecto WinForms (genera Estudiantes.exe)
   ├─ Main.csproj                → referencia a Negocios y Entidades
   ├─ Program.cs                 → Main, en la raíz del proyecto de UI
   └─ Presentacion/
      ├─ Formulario.cs
      ├─ Formulario.Designer.cs
      └─ Formulario.resx
```

### Notas sobre la jerarquía

- `Main` se ubica en la **raíz del proyecto de presentación**, porque el punto de entrada
  es responsabilidad de la UI (activa estilos y abre el primer formulario).
  Las bibliotecas (`Datos`, `Negocios`, `Entidades`) no tienen `Main`.
- Los archivos `Estudiante.cs` y `EstudianteNegocio.cs` sueltos en la raíz de `NTier`
  son plantillas vacías (`Class1`). **No se usan.** Déjalos hasta que decidas limpiarlos.
- La carpeta `Capas` antes contenía `Negocios.csproj`. Renombrarla a `Negocios` es
  opcional, pero mejora la claridad.
- No crear un proyecto extra llamado `Presentacion`: duplicaría la capa de UI.

## 6. Estructura de datos

```csharp
namespace Entidades
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Nota { get; set; }
    }
}
```

Reglas:

- El `Id` es **autoincremental** y lo asigna la capa `Datos`, nunca la UI.
- `ObtenerTodos()` devuelve una **copia**: `new List<Estudiante>(_estudiantes)`.
  Nunca se devuelve la referencia interna: eso rompe el encapsulamiento.
- Se guarda el **objeto** `Estudiante`, no un texto formateado (`"Nombre: ... Nota: ..."`).
- No se usa `Console.WriteLine` dentro de `Datos`: mostrar es trabajo de Presentación.

## 7. Requisitos funcionales

| Operación | Comportamiento esperado |
|---|---|
| Crear | Registrar nombre y nota; asignar un `Id` nuevo automáticamente. |
| Listar | Mostrar todos los estudiantes en un `DataGridView`. |
| Modificar | Seleccionar una fila, cambiar nombre y nota, guardar por `Id`. |
| Eliminar | Borrar el estudiante seleccionado, con confirmación previa. |
| Limpiar | Vaciar los controles y la selección de la grilla. |

## 8. Reglas de negocio (solo en `Negocios`)

- Nombre: no vacío y con al menos **3 caracteres**.
- Nota: entre **0 y 10**, inclusive.
- `Id` mayor que 0 para modificar o eliminar.

La interfaz **no** valida estas reglas: solo muestra el resultado que devuelve Negocios.

## 9. Métodos sugeridos (diseño, no implementación)

**Datos — `EstudianteDatos`**

```csharp
void Agregar(Estudiante estudiante);
List<Estudiante> ObtenerTodos();
Estudiante ObtenerPorId(int id);
bool Actualizar(Estudiante estudiante);
bool Eliminar(int id);
```

**Negocios — `EstudianteNegocio`**

```csharp
bool Registrar(string nombre, double nota);
List<Estudiante> Listar();
bool Modificar(int id, string nombre, double nota);
bool Eliminar(int id);
```

**Presentación — `Formulario`**

- `btnGuardar_Click` → llama a `Registrar`.
- `btnModificar_Click` → toma el `Id` de la fila seleccionada y llama a `Modificar`.
- `btnEliminar_Click` → confirma y llama a `Eliminar`.
- `btnLimpiar_Click` → limpia controles.
- Método privado `RefrescarGrilla()` → llama a `Listar()` y actualiza el `DataGridView`.

Controles sugeridos: `TextBox` (nombre), `NumericUpDown` (nota, 0–10),
`DataGridView`, y los cuatro botones.

## 10. Desarrollo por fases

### Fase 0 — Comprensión
Dibuja en papel el diagrama de capas con sus flechas.
- ¿Por qué la flecha de Datos no puede apuntar a la UI?
- Si mañana cambias WinForms por consola, ¿qué capas no se tocan?

### Fase 1 — Entidades
Crea el proyecto `Entidades` y la clase `Estudiante`.
- ¿Por qué esta clase no tiene métodos para guardar?
- ¿Quién asigna el `Id` y por qué no es la UI?

### Fase 2 — Datos
Convierte `List<string>` en `List<Estudiante>` e implementa los cinco métodos.
- ¿Por qué `ObtenerTodos()` devuelve una copia?
- ¿Qué pasa si dos estudiantes tienen el mismo nombre? ¿Para qué sirve el `Id`?

### Fase 3 — Negocios
Implementa los métodos con las validaciones de la sección 8.
- ¿Por qué la validación no va en `Datos` ni en el botón del formulario?
- Si `Registrar` devuelve `false`, ¿qué falta para mostrar un mensaje útil?

### Fase 4 — Presentación
Conecta los botones y la grilla.
- ¿A qué capa llama el evento del botón? ¿Por qué no llama directamente a `Datos`?
- ¿Cómo obtienes el `Id` de la fila seleccionada?

### Fase 5 — Pruebas
Prueba: nombre vacío, nombre de 2 caracteres, nota −1, nota 11, `Id` inexistente,
eliminar dos veces seguidas.
- ¿Qué capa detecta cada error?
- Para persistir en JSON en vez de memoria, ¿qué capa se modificaría?

## 11. Errores típicos

| Síntoma | Causa probable |
|---|---|
| "El tipo o el namespace no existe" | Falta una referencia entre proyectos. |
| Cambias la grilla y se alteran los datos sin pasar por Negocios | Se devolvió la lista interna en vez de una copia. |
| La validación funciona en un botón pero no en otro | Está en la UI en vez de centralizada en Negocios. |
| `Console.WriteLine` dentro de `Datos` | Responsabilidad mezclada. |
| El `Id` siempre es 0 | Se asigna en la UI o no se incrementa en Datos. |

## 12. Criterios de evaluación

| Criterio | Peso |
|---|---|
| Arquitectura y dependencias correctas | 30% |
| Funcionalidad CRUD completa | 35% |
| Calidad de código (nombres, encapsulamiento, capas limpias) | 20% |
| Pruebas y reflexión final | 15% |

## 13. Entregable

Proyecto que compile + media página con el diagrama de capas y las respuestas
a las preguntas de control de la sección 10.

## 14. Glosario

- **Capa:** módulo con una única responsabilidad, delimitado por un proyecto.
- **Acoplamiento:** grado en que una capa depende de otra. Se busca bajo.
- **Encapsulamiento:** ocultar los datos internos (por eso se copia la lista).
- **Entidad:** objeto que representa algo del problema (el estudiante).
- **Repositorio:** clase que guarda y recupera entidades (`EstudianteDatos`).
- **Regla de negocio:** restricción impuesta por el negocio (nota entre 0 y 10).
- **Composition root:** lugar donde se crean las dependencias; en este nivel, `Main`.

## 15. Metodología de trabajo

El tutor da el mapa, las pistas y las preguntas. El estudiante escribe el código.

Protocolo cuando te trabes:

1. Lee el error en voz alta y subraya lo que no entiendes.
2. Identifica en qué capa estás.
3. Reduce el problema: comenta todo y prueba la línea mínima.
4. Pregunta diciendo: **qué escribí, qué esperaba, qué pasó**.

No copies soluciones: escríbelo a mano, ejecútalo y lee los errores.
