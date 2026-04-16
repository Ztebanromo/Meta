# 📖 Manual de Inicio - MetaGenerator Domain

Bienvenido a la etapa de desarrollo de la zona **Core (Dominio)** de MetaGenerator. Este documento te guiará para poner a prueba el código generado y asegurar que las reglas de negocio se cumplen.

## 🎯 Objetivo de la Fase Actual
Hemos construido los cimientos del sistema:
- **Enums**: Estados del pipeline (`Extraction`, `StackDefinition`, etc.).
- **Value Objects**: Estructuras inmutables para el Stack Tecnológico y Entidades.
- **ProjectContext**: La entidad raíz que garantiza que el flujo de IA sea siempre hacia adelante.

## 🚀 Cómo poner a prueba el Test

He creado un script automatizado para que no tengas que escribir comandos complejos. Sigue estos pasos:

### 1. Requisitos previos
- Tener instalado **.NET 10 SDK**.
- Usar una terminal con **PowerShell**.

### 2. Ejecución del Test
En la raíz del proyecto, ejecuta el siguiente comando:

```powershell
.\verify_domain.ps1
```

### 3. ¿Qué verifica este test?
El script realizará 3 acciones automáticas:
1. **Restore**: Descarga las dependencias necesarias.
2. **Build**: Compila la capa de Dominio y el proyecto de Pruebas.
3. **Test**: Ejecuta 4 pruebas unitarias críticas sobre `ProjectContext`:
    - ✅ **Inicio Correcto**: Verifica que un proyecto nuevo empiece en fase `Extraction`.
    - ✅ **Avance de Fase**: Valida que se puede pasar de una fase a la siguiente (e.j. de `Extraction` a `StackDefinition`).
    - ✅ **Regla Anti-Retroceso**: Asegura que el sistema **lanza un error** si alguien intenta volver a una fase anterior (regla de oro de este orquestador).
    - ✅ **Persistencia de Estado**: Verifica que mantenerse en la misma fase sea una operación válida.

## 📂 Estructura de Archivos de Prueba
Si deseas ver cómo están escritos los tests, puedes encontrarlos aquí:
- [src/MetaGenerator.Tests/ProjectContextTests.cs](file:///c:/Users/ygnac/OneDrive/Escritorio/filtrodesing/src/MetaGenerator.Tests/ProjectContextTests.cs)

## 🛠️ Próximos Pasos sugeridos
Una vez que veas el mensaje `[OK] VERIFICACION EXITOSA`, estamos listos para:
1. Implementar los **Casos de Uso** en `MetaGenerator.Application`.
2. Integrar **Semantic Kernel** para la fase de `Extraction`.

---
*Documento generado por Antigravity - Senior Software Architect.*
