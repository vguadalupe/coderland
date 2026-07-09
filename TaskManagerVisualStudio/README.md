# Task Manager - Visual Studio .NET + Angular

Proyecto de ejemplo para practicar un challenge Full Stack Senior con arquitectura sencilla tipo SDD.

## Abrir en Visual Studio

1. Descomprime el ZIP.
2. Abre `TaskManagerVisualStudio.sln` en Visual Studio 2022.
3. Selecciona `TaskApi` como Startup Project.
4. Ejecuta con el perfil `http` o `https`.

El backend queda configurado para correr en:

```text
http://localhost:5000
```

## Estructura

```text
TaskManagerVisualStudio/
├─ TaskManagerVisualStudio.sln
├─ backend/
│  └─ TaskApi/
│     ├─ Controllers/
│     ├─ Models/
│     ├─ Services/
│     ├─ Properties/launchSettings.json
│     ├─ TaskApi.csproj
│     ├─ TaskApi.http
│     └─ Program.cs
└─ frontend/
   └─ task-manager/
      ├─ src/app/
      ├─ angular.json
      ├─ package.json
      └─ tsconfig.json
```

## SDD liviano

### Feature
Gestionar tareas pendientes.

### User stories
- Como usuario quiero listar tareas para ver mis pendientes.
- Como usuario quiero crear una tarea con título obligatorio.
- Como usuario quiero marcar una tarea como completada.
- Como usuario quiero eliminar una tarea.

### Acceptance Criteria
- `GET /api/tasks` devuelve todas las tareas.
- `POST /api/tasks` crea una tarea si `title` no está vacío.
- `PUT /api/tasks/{id}/complete` marca una tarea como completada.
- `DELETE /api/tasks/{id}` elimina una tarea existente.

## Ejecutar backend desde terminal

```bash
cd backend/TaskApi
dotnet restore
dotnet run --launch-profile http
```

## Probar endpoints en Visual Studio

Abre el archivo:

```text
backend/TaskApi/TaskApi.http
```

Desde ahí puedes ejecutar:

```http
GET    /api/tasks
POST   /api/tasks
PUT    /api/tasks/{id}/complete
DELETE /api/tasks/{id}
```

## Ejecutar frontend Angular

En otra terminal:

```bash
cd frontend/task-manager
npm install
npm start
```

Frontend:

```text
http://localhost:4200
```

Backend esperado por Angular:

```text
http://localhost:5000/api/tasks
```

## Nota para challenge

Para una prueba de 60 minutos, mantén esta idea:

```text
Controller → Service → Model
```

Es suficiente para mostrar orden, separación de responsabilidades y entrega funcional sin sobrediseñar.
