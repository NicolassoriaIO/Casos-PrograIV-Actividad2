# Patrones de diseño — Actividad 2

Trabajo académico individual de la asignatura **Programación IV** de la **Universidad Privada Domingo Savio**, sede Santa Cruz.

**Estudiante:** Nicolás Soria Yabeta  
**Docente:** David Serrudo Terrazas

## Objetivo

Resolver tres casos de implementación en C#, aplicando un patrón de diseño distinto en cada uno y demostrando los cambios solicitados.

## Casos

| Proyecto | Caso | Patrón |
|---|---|---|
| Caso1 | Configuración compartida de una farmacia | Singleton |
| Caso2 | Canales de avisos de un consultorio | Strategy |
| Caso3 | Alertas de stock de una ferretería | Observer |

Los envíos de mensajes y correos se simulan mediante la consola; no utilizan servicios externos.

## Ejecución

Requisito: .NET SDK 10.

Desde la raíz del repositorio:

```powershell
dotnet run --project Caso1
dotnet run --project Caso2
dotnet run --project Caso3
```

## Material de partida

Los casos originales fueron proporcionados por el docente en el repositorio de la asignatura:

https://github.com/technovahosting/2026-upds-ProgramacionIV-estudiantes

Este repositorio contiene las soluciones desarrolladas con fines educativos. No es un producto destinado a uso en producción.