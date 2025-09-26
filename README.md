# App Store

Este proyecto se desarrolló usando ASP.NET Core MVC 9 y se generó a través de la [CLI de .NET.](https://learn.microsoft.com/en-us/dotnet/core/tools/)

## Descripción

Este es un proyecto diseñado para el estudio, la práctica, en el desarrollo de aplicaciones web con el patrón MVC. Sirve como una implementación práctica de los conceptos aprendidos en el curso de Udemy **"ASP.NET Core MVC and C# Bootcamp - Desde las Bases a Expert"**, impartido por el profesor **_Vaxi Drez_**.

## Configuración y Ejecución en Modo Desarrollo

Sigue estos pasos para poner el proyecto en marcha en tu entorno local:

1. Instala de la extesión SQLite para visualizar la base de datos.

2. Has la migración de las tablas a la base de datos con los comandos:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add NombreDeTuMigracion
dotnet ef database update
```

3. Inicio del Servidor Local

```bash
dotnet watch
```

Una vez que el servidor esté activo, abre tu navegador web y navega a http://localhost:5000/. La aplicación se recargará automáticamente cada vez que realices modificaciones en el código fuente.
