# Práctica: CRUD de Estudiantes con arquitectura N-Tier

**Lenguaje:** C# · **Interfaz:** Windows Forms · **Persistencia:** `List<Estudiante>` estática en memoria

> Documento vivo: se actualiza a medida que avanza la práctica. Última revisión: estado del proyecto tras la revisión de código.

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
5. Generar identificadores únicos que **nunca se reutilizan**.
6. Centralizar las validaciones en la capa de negocios.
7. Conectar un formulario WinForms con la capa de negocios sin saltarse capas.
8. Explicar el rol que cumple el "controlador" en WinForms.

## 3. Contexto

La universidad necesita gestionar una lista pequeña de estudiantes durante la práctica.
No se usa base de datos real: la información existe mientras el proceso está vivo.
La lista actúa como **"base de datos en memoria"**, lo que permite concentrarse en lo
importante de esta práctica: **la arquitectura**.

---

## 4. Arquitectura de 4 capas

```text
Presentación (WinForms)  ──►  Negocios  ──►  Datos  ──►  Entidades
```

| Capa | Proyecto | Responsabilidad |
|---|---|---|
| Entidades | `Entidades` | Representar al estudiante. Sin lógica. |
| Datos | `Datos` | Guardar, buscar, actualizar y borrar en `List<Estudiante>`. Dueño del `Id`. |
| Negocios | `Negocios` (carpeta `Capas`) | Validar reglas y orquestar las operaciones. |
| Presentación | `Estudiantes` (`Presentation.csproj`) | Mostrar datos, capturar acciones y mensajes. |

### 4.1 Regla de dependencias

Las flechas apuntan **hacia abajo**. Nunca al revés.

| Proyecto | Puede referenciar | NO puede referenciar |
|---|---|---|
| `Entidades` | nada | todos los demás |
| `Datos` | `Entidades` | `Negocios`, UI |
| `Negocios` | `Datos`, `Entidades` | UI |
| `Estudiantes` (UI) | `Negocios`, `Entidades` | nadie lo referencia |

> **Concepto clave:** una *capa* se delimita con un **proyecto**, no con una carpeta.
> C# compila según el `namespace`, no según la ruta. El proyecto `Estudiantes` **es** la
> capa de presentación; la carpeta `Presentacion/` solo agrupa los formularios.

### 4.2 N-Tier vs. MVC (¿quién es el controlador?)

N-Tier responde *"¿cómo separo el sistema en capas?"*; MVC responde
*"¿cómo organizo la interacción del usuario?"*. No son lo mismo.

| MVC | En este proyecto WinForms N-Tier |
|---|---|
| Vista | `Formulario.Designer.cs` + `DataGridView` |
| Controlador | `Formulario.cs`, en los eventos (`btnGuardar_Click`, etc.) |
| Modelo | `Entidades` + `Datos` + `Negocios` |

En WinForms **no hay un `EstudiantesController.cs`**: el controlador es el *code-behind*
del formulario. El **orquestador de la operación** es `Negocios`. No crear una clase
`EstudianteController` inventada: duplicaría responsabilidades.

---

## 5. Jerarquía real de la solución

```text
NTier/
├─ NTier.slnx                      → referencia a los 4 proyectos
├─ Entidades/
│  ├─ Entidades.csproj             → netstandard2.0, sin referencias
│  └─ Estudiante.cs                → Id, Nombre, Nota
├─ Datos/
│  ├─ Datos.csproj                 → referencia a Entidades
│  └─ EstudianteDatos.cs           → List<Estudiante> estática + contador estático
├─ Capas/                          → carpeta histórica; ensamblado Negocios
│  ├─ Negocios.csproj              → referencia a Datos y Entidades
│  └─ EstudianteNegocio.cs         → validaciones y orquestación
└─ Estudiantes/                    → proyecto WinForms (Estudiantes.exe)
   ├─ Presentation.csproj          → referencia a Negocios y Entidades
   ├─ Program.cs                   → Main en la raíz del proyecto de UI
   └─ Presentacion/
      ├─ Formulario.cs
      ├─ Formulario.Designer.cs
      └─ Formulario.resx
```

### Notas sobre la jerarquía

- `Main` va en la **raíz del proyecto de presentación**. Es el *composition root*: el
  único lugar que puede conocer todas las capas. Las bibliotecas no tienen `Main`.
- El proyecto de UI antes se llamaba `Main.csproj` y ahora es `Presentation.csproj`.
  `NTier.slnx` debe apuntar al nombre nuevo, si no la solución no carga.
- Los archivos `Estudiante.cs` y `EstudianteNegocio.cs` sueltos en la raíz son plantillas
  vacías (`Class1`). No se usan.
- No crear un proyecto extra llamado `Presentacion`: duplicaría la capa de UI.
- La UI es .NET Framework 4.8 y las bibliotecas son `netstandard2.0`: **es compatible**.

---

## 6. Relaciones entre bibliotecas y `Main`

### 6.1 Referencias (tiempo de compilación)

```text
Estudiantes ────► Negocios ────► Datos ────► Entidades
     │               │             │
     └───────────────┴─────────────┴────► Entidades
```

Las referencias son **transitivas** en proyectos SDK-style: desde la UI *podrías* ver
tipos de `Datos` aunque no los referencies directamente. **Que el compilador te deje no
significa que debas hacerlo.** La regla de capas es disciplina, no una restricción del
compilador. Por eso se declaran explícitamente las referencias que realmente se usan.

### 6.2 Llamadas (tiempo de ejecución)

```text
Main()
 └─ Application.Run(new Formulario())          ← solo arranca la UI
      └─ btnGuardar_Click(...)                 ← controlador de UI
           └─ EstudianteNegocio.Registrar(...) ← orquestador / valida
                └─ EstudianteDatos.Guardar(...) ← repositorio
                     └─ List<Estudiante>.Add   ← entidad
```

La **ida** son llamadas; la **vuelta** son datos:

```text
Datos ── List<Estudiante> / bool ──► Negocios ──► Formulario ──► DataGridView
```

`Main` **no** debe validar, crear la lista ni hacer `new EstudianteDatos()` directamente.

---

## 7. Estructura de datos

```csharp
namespace Entidades
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Nota { get; set; }

        public Estudiante(int id, string nombre, double nota)
        {
            Id = id;
            Nombre = nombre;
            Nota = nota;
        }

        public override string ToString() =>
            $"Id: {Id}, Nombre: {Nombre}, Nota: {Nota}";
    }
}
```

### 7.1 Reglas del `Id`

- Es **atributo de la entidad** y lo asigna **Datos**, nunca la UI ni Negocios.
- La lista y el contador son **`static`**: la lista es la "base de datos" y el contador
  es su generador de identidad. Si uno es `static`, el otro también debe serlo.
- Los Ids **nunca se reutilizan**: se usa `++siguienteId`. No usar `Max(e => e.Id) + 1`,
  porque al borrar el último permite que un Id viejo apunte a otra persona distinta.
- `int` **nunca es `null`**: validar con `id <= 0`, jamás `id == null` (CS0472).
- Convención C#: propiedades y métodos públicos en `PascalCase` (`Id`, `Listar`,
  `Actualizar`), no `ID`, `listarEstudiantes` ni `actualizar`.

### 7.2 Encapsulamiento

```csharp
private static readonly List<Estudiante> _estudiantes = new List<Estudiante>();
private static int _siguienteId = 0;

public List<Estudiante> ListaE() => new List<Estudiante>(_estudiantes);  // copia ✅
```

- `ListaE()` devuelve una **copia de la lista**, nunca la referencia interna.
- La copia es **superficial**: contiene los **mismos objetos** `Estudiante`. Si entregas
  uno de esos objetos a la UI y la UI hace `e.Nota = 999`, estás modificando la BD sin
  pasar por las validaciones. Por eso no conviene exponer un `Consultar(id)` que devuelva
  la entidad viva; si hace falta, devolver un clon:
  `new Estudiante(e.Id, e.Nombre, e.Nota)`.
- Se guarda el **objeto**, no texto formateado (`"Nombre: ... Nota: ..."`).
- No se usa `Console.WriteLine` en `Datos`: mostrar es trabajo de Presentación.

---

## 8. Requisitos funcionales

| Operación | Comportamiento esperado |
|---|---|
| Crear | Registrar nombre y nota; Datos asigna un `Id` nuevo y no reutilizado. |
| Listar | Devolver `List<Estudiante>` y mostrarlo en un `DataGridView`. |
| Modificar | Seleccionar una fila, cambiar **nombre y nota**, guardar por `Id`. |
| Eliminar | Borrar el estudiante seleccionado por `Id`, con confirmación previa. |
| Limpiar | Vaciar los controles y la selección de la grilla. |

---

## 9. Reglas de negocio (solo en `Negocios`)

- Nombre: no vacío y con al menos **3 caracteres**.
- Nota: entre **0 y 10**, inclusive.
- `Id` mayor que 0 para modificar o eliminar (`id <= 0` → inválido).

La interfaz **no** valida estas reglas: solo muestra el resultado que devuelve Negocios.

---

## 10. Métodos por capa

### Datos — `EstudianteDatos`

```csharp
void Guardar(string nombre, double nota);
List<Estudiante> ListaE();
bool Actualizar(int id, string nombre, double nota);
bool Eliminar(int id);
```

Implementación clave del guardado:

```csharp
public void Guardar(string nombre, double nota)
{
    _estudiantes.Add(new Estudiante(++_siguienteId, nombre, nota));
}
```

**No incluir** `consultarID(nombre)`: buscar por nombre falla con nombres repetidos y
impide renombrar. Toda búsqueda para modificar/eliminar es por `Id`.

### Negocios — `EstudianteNegocio`

```csharp
bool Registrar(string nombre, double nota);
List<Estudiante> Listar();
bool Modificar(int id, string nombre, double nota);
bool Eliminar(int id);
```

- `Listar()` devuelve objetos para el `DataGridView`, **nunca un `string` formateado**.
- `Modificar` recibe el nombre **nuevo** y se lo pasa a `Datos.Actualizar`.
- Cada método valida antes de llamar a Datos y devuelve `bool` (o la lista).

### Presentación — `Formulario`

- `btnGuardar_Click` → `negocio.Registrar(nombre, nota)`.
- `btnModificar_Click` → toma `_idSeleccionado` y llama a `negocio.Modificar(id, nombre, nota)`.
- `btnEliminar_Click` → confirma y llama a `negocio.Eliminar(id)`.
- `btnLimpiar_Click` → limpia controles.
- `RefrescarGrilla()` → `dataGridView.DataSource = negocio.Listar()`.

Controles sugeridos: `TextBox` (nombre), `NumericUpDown` (nota, 0–10), `DataGridView`,
cuatro botones y un campo `private int _idSeleccionado;`.

---

## 11. Flujo completo de una operación (Guardar)

```text
1. btnGuardar_Click        lee txtNombre y numericNota
2. negocio.Registrar(...)  valida: nombre ≥ 3, nota 0..10
3. datos.Guardar(...)      ++siguienteId → new Estudiante(id, nombre, nota) → Add
4. Registrar devuelve true → sube hasta el botón
5. RefrescarGrilla()       negocio.Listar() → datos.ListaE() (copia) → grilla
```

Si la validación falla en el paso 2, el paso 3 **nunca ocurre**. Negocios es el guardián.

---

## 12. Desarrollo por fases

### Fase 0 — Comprensión
Dibuja el diagrama de capas con sus flechas.
- ¿Por qué la flecha de Datos no puede apuntar a la UI?
- Si mañana cambias WinForms por consola, ¿qué capas no se tocan?

### Fase 1 — Entidades
Crea el proyecto `Entidades` y la clase `Estudiante` con `Id`, `Nombre` y `Nota`.
- ¿Por qué esta clase no tiene métodos para guardar?
- ¿Quién asigna el `Id` y por qué no es la UI?

### Fase 2 — Datos
Repositorio con lista estática y contador estático.
- ¿Por qué lista y contador deben ser `static` los dos?
- ¿Por qué no usar `Max(e => e.Id) + 1`?
- ¿Por qué `ListaE()` devuelve una copia? ¿Es una copia profunda?

### Fase 3 — Negocios
Métodos con validaciones centralizadas.
- ¿Por qué la validación no va en `Datos` ni en el botón?
- ¿Por qué `listarEstudiantes()` que devuelve `String` está mal?
- ¿Por qué `id == null` no funciona sobre un `int`?

### Fase 4 — Presentación
Conecta botones y grilla; el evento solo llama a Negocios.
- ¿A qué capa llama el evento del botón?
- ¿Cómo obtienes el `Id` de la fila seleccionada?
- Si el botón guarda bien pero olvidas `RefrescarGrilla()`, ¿la app está mal o solo se ve mal?

### Fase 5 — Pruebas
Prueba: nombre vacío, nombre de 2 caracteres, nota −1, nota 11, `Id` inexistente,
eliminar dos veces seguidas, dos estudiantes con el mismo nombre, borrar el último y
agregar otro (verificar que el Id **no** se reutiliza).
- ¿Qué capa detecta cada error?
- Para persistir en JSON en vez de memoria, ¿qué capa se modificaría?

---

## 13. Errores típicos (encontrados durante la práctica)

| Síntoma | Causa probable |
|---|---|
| "El tipo o el namespace no existe" | Falta una referencia entre proyectos. |
| La solución no abre el proyecto de UI | `NTier.slnx` apunta a `Main.csproj` en vez de `Presentation.csproj`. |
| Dos estudiantes con el mismo Id | Lista `static` pero contador de instancia, o `Max()+1` tras borrar. |
| Un Id viejo modifica a otra persona | Se reutilizó un Id eliminado. |
| `CS0472`: la comparación siempre es falsa | `id == null` sobre un `int`. Usar `id <= 0`. |
| Cambias la grilla y se alteran los datos | Se devolvió la referencia interna en vez de una copia. |
| Modificas un `Estudiante` y cambia la BD | Copia superficial: el objeto entregado es el real. |
| El `DataGridView` no muestra nada | `Listar()` devuelve un `String` en vez de `List<Estudiante>`. |
| No se puede renombrar | `Modificar`/`Actualizar` no reciben el nombre nuevo. |
| Validación funciona en un botón pero no en otro | Está en la UI en vez de centralizada en Negocios. |
| `Console.WriteLine` dentro de `Datos` | Responsabilidad mezclada. |

---

## 14. Estado actual y plan pendiente

**Hecho:** 4 proyectos en la solución; entidad con `Id`; lista estática con copia en
`ListaE()`; contador estático declarado; métodos por Id en Datos y Negocios; solución
apuntando a `Presentation.csproj`; formulario centrado y titulado.

**Pendiente (en este orden):**

1. Usar `++siguienteId` en `Guardar` y borrar `nuevoID()` (`Max()+1`).
2. Reemplazar `listarEstudiantes()` por `List<Estudiante> Listar()`.
3. Cambiar `id == null` por `id <= 0`.
4. `Modificar(int id, string nombre, double nota)` y `Actualizar(int id, string nombre, double nota)`.
5. Borrar `consultarID`; decidir si `Consultar` devuelve clon o se elimina.
6. Agregar referencia a `Entidades` en `Negocios.csproj` y `Presentation.csproj`.
7. Uniformar nombres a `PascalCase` (`Id`, `Listar`, `Actualizar`, `Eliminar`).
8. Construir el formulario: controles, eventos, `_idSeleccionado` y `RefrescarGrilla()`.

> No pasar al formulario hasta el paso 6: sin `Listar()`, la UI se verá obligada a
> llamar a `Datos` directamente y romperá N-Tier.

---

## 15. Criterios de evaluación

| Criterio | Peso |
|---|---|
| Arquitectura y dependencias correctas | 30% |
| Funcionalidad CRUD completa | 35% |
| Calidad de código (Ids, copias, nombres, capas limpias) | 20% |
| Pruebas y reflexión final | 15% |

## 16. Entregable

Proyecto que compile + media página con el diagrama de capas y las respuestas
a las preguntas de control de la sección 12.

## 17. Glosario

- **Capa:** módulo con una única responsabilidad, delimitado por un proyecto.
- **Acoplamiento:** grado en que una capa depende de otra. Se busca bajo.
- **Encapsulamiento:** ocultar los datos internos (por eso se copia la lista).
- **Copia superficial:** se copia la lista, pero los objetos dentro son los mismos.
- **Entidad:** objeto que representa algo del problema (el estudiante).
- **Repositorio:** clase que guarda y recupera entidades (`EstudianteDatos`).
- **Regla de negocio:** restricción impuesta por el negocio (nota entre 0 y 10).
- **Composition root:** lugar donde se crean las dependencias; en este nivel, `Main`.
- **Referencia transitiva:** poder ver tipos de un proyecto indirecto; no autoriza a usarlos.

## 18. Metodología de trabajo

El tutor da el mapa, las pistas y las preguntas. El estudiante escribe el código.

Protocolo cuando te trabes:

1. Lee el error en voz alta y subraya lo que no entiendes.
2. Identifica en qué capa estás.
3. Reduce el problema: comenta todo y prueba la línea mínima.
4. Pregunta diciendo: **qué escribí, qué esperaba, qué pasó**.

No copies soluciones: escríbelo a mano, ejecútalo y lee los errores.
