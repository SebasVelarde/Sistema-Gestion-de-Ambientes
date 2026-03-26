# Sistema de Gestión de Ambientes Escolares

Sistema de gestión de ambientes de una institución educativa desarrollado en C# (.NET), aplicando herencia, polimorfismo y listas iterativas para administrar aulas, oficinas y laboratorios.

## Descripción

El sistema permite registrar, consultar y listar los distintos ambientes físicos de una escuela (aulas, oficinas y laboratorios), cada uno con sus características específicas. Utiliza una lista genérica de objetos con verificación de duplicados y un menú interactivo por consola.

## Estructura de Clases

```
cAmbiente (clase base)
├── cAula          → NroCarpetas, TieneProyector
├── cOficina       → NroEscritorios, Responsable
└── cLaboratorio   → NroEquipos, TieneProyector

cListaObjetos      → Wrapper sobre cLista con búsqueda por índice y control de duplicados
cGestionAmbientes  → Clase gestora principal (menú, registro, listados, consulta)
```

## Funcionalidades

### Registro
- Agregar aulas (con número de carpetas y proyector)
- Agregar oficinas (con número de escritorios y responsable)
- Agregar laboratorios (con número de equipos y proyector)
- Validación de ID único al registrar (no permite duplicados)

### Consulta
- Búsqueda de ambiente por ID con visualización detallada

### Listados
- Todos los ambientes registrados
- Filtrado por tipo: solo aulas, solo oficinas o solo laboratorios
- Presentación tabular con columnas alineadas

## Conceptos Aplicados

- **Herencia:** jerarquía `cAmbiente → cAula / cOficina / cLaboratorio`, donde cada clase hija extiende los atributos de la clase base
- **Polimorfismo:** métodos virtuales `Leer()`, `LeerDatos()`, `Mostrar()`, `MostrarDatos()` y `Escribir()` sobrescritos en cada clase derivada con `override`
- **Encapsulamiento:** atributos protegidos (`protected`) con propiedades públicas de acceso
- **Lista iterativa genérica:** almacenamiento mediante `cListaObjetos` que envuelve una `cLista` con operaciones de búsqueda, agregado y recorrido
- **Delegados (`Action<Object>`):** el método `ProcesarObjetos` recibe una función como parámetro para aplicar operaciones personalizadas sobre cada elemento de la lista
- **Filtrado por tipo con `is`:** los listados específicos usan el operador `is` para identificar el tipo concreto de cada ambiente en tiempo de ejecución
- **Datos precargados:** el constructor de `cGestionAmbientes` inicializa ambientes de ejemplo para pruebas inmediatas

## Archivos del Proyecto

| Archivo               | Descripción                                        |
|-----------------------|----------------------------------------------------|
| `Program.cs`          | Punto de entrada de la aplicación                  |
| `cGestionAmbiente.cs` | Clase gestora con menú, registro y listados        |
| `cAmbiente.cs`        | Clase base con ID, denominación y ubicación        |
| `cAula.cs`            | Hereda de cAmbiente (carpetas, proyector)          |
| `cOficina.cs`         | Hereda de cAmbiente (escritorios, responsable)     |
| `cLaboratorio.cs`     | Hereda de cAmbiente (equipos, proyector)           |
| `cListaObjetos.cs`    | Lista genérica con control de duplicados           |

## Compilación

El proyecto fue desarrollado en **Visual Studio** (Windows) con **.NET Console App**:

1. Abrir Visual Studio y crear un proyecto de consola C#
2. Agregar todos los archivos `.cs` al proyecto
3. Compilar y ejecutar (Ctrl + F5)

**Nota:** el proyecto utiliza una clase `cLista` del namespace `AppListaIterativa` que debe estar referenciada en el proyecto (librería de lista iterativa).

## Tecnologías

- C# (.NET)
- Visual Studio (IDE)
- Programación Orientada a Objetos
- Listas iterativas
