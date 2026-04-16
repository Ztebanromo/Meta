# MetaGenerator - AI Orchestrator Backend

## 🚀 Descripción
MetaGenerator es un orquestador de Inteligencia Artificial avanzado diseñado para gestionar flujos de trabajo multi-agente, memoria contextual y ejecución distribuida.

## 🏗️ Arquitectura
El proyecto implementa **Clean Architecture**, dividiéndose en 4 capas principales:

1.  **Domain**: Entidades, excepciones de negocio y lógica pura. Sin dependencias externas.
2.  **Application**: Casos de uso, DTOs, interfaces y lógica de orquestación (CQRS con MediatR).
3.  **Infrastructure**: Implementaciones concretas de persistencia (SQL Server), caché (Redis) y el núcleo de IA (Semantic Kernel).
4.  **Api**: Endpoints REST, WebSockets (SignalR) para streaming de IA y configuración de la Inyección de Dependencias.

## 🛠️ Stack Tecnológico
- **Runtime**: .NET 10
- **IA**: Microsoft Semantic Kernel
- **Base de Datos**: SQL Server (EF Core)
- **Caché/Messaging**: Redis (StackExchange.Redis)
- **Real-time**: SignalR
- **Patrones**: CQRS, Repository, Unit of Work.

## ⚙️ Pasos para Compilar
1. Asegúrate de tener instalado el SDK de .NET 10.
2. Restaurar dependencias:
   ```bash
   dotnet restore
   ```
3. Compilar la solución:
   ```bash
   dotnet build
   ```
4. Ejecutar la API:
   ```bash
   dotnet run --project src/MetaGenerator.Api/MetaGenerator.Api.csproj
   ```

---
*Escafolding generado por Antigravity - Senior Software Architect.*
