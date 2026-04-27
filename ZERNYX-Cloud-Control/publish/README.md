# ZERNYX Cloud Control

ZERNYX Cloud Control es una herramienta de escritorio desarrollada en C# WinForms para controlar, auditar y reportar costos cloud orientados a entornos Azure en pequeñas y medianas empresas.

El objetivo del sistema es brindar una vista clara sobre recursos activos, costos mensuales estimados, oportunidades de ahorro y hallazgos operativos que permitan mejorar la gestión cloud.

---

## Descripción general

ZERNYX Cloud Control permite registrar recursos cloud, analizar sus costos, detectar oportunidades de optimización y generar reportes ejecutivos para clientes o áreas internas.

Está pensado como una herramienta simple, práctica y comercialmente útil para soporte técnico, consultoría IT, administración cloud y auditorías de infraestructura.

---

## Funcionalidades principales

### Dashboard ejecutivo

Permite visualizar rápidamente:

- Recursos cloud registrados.
- Recursos activos.
- Costo mensual estimado.
- Alertas críticas.
- Ahorro potencial.
- Tabla general de recursos.
- Panel de alertas de auditoría.

---

### Recursos Azure

Permite administrar recursos cloud de forma manual:

- Agregar recurso.
- Editar recurso seleccionado.
- Eliminar recurso.
- Refrescar tabla.
- Registrar nombre, tipo, región, estado, costo, responsable y notas.

Ejemplos de recursos:

- Virtual Machine.
- Storage Account.
- Azure SQL.
- App Service.
- Recursos sin uso o pendientes de revisión.

---

### Costos cloud

Permite registrar y consultar costos mensuales:

- Alta de costos por servicio.
- Eliminación de costos.
- Visualización de monto por servicio.
- Total mensual estimado.
- Categorías como Compute, Storage, Database, App Service, entre otras.

---

### Auditoría

Incluye un motor simple de auditoría local que permite recalcular hallazgos según los recursos registrados.

Detecta casos como:

- Recursos sin uso.
- Recursos inactivos.
- Recursos apagados.
- Costos por encima del umbral de advertencia.
- Costos por encima del umbral crítico.
- Recursos sin responsable asignado.
- Recursos sin documentación operativa.

Cada hallazgo incluye:

- Severidad.
- Título.
- Recurso afectado.
- Recomendación.
- Ahorro estimado.

---

### Reportes

Permite generar reportes ejecutivos en formato TXT y exportaciones CSV.

Incluye:

- Reporte ejecutivo TXT.
- Exportación de recursos CSV.
- Exportación de costos CSV.
- Resumen de costos, recursos y hallazgos.
- Recomendaciones operativas.

---

### Configuración

Permite definir parámetros de la empresa o cliente:

- Nombre de empresa.
- Moneda.
- Umbral de advertencia.
- Umbral crítico.
- Nombre del consultor o marca.

---

## Tecnología utilizada

- C#
- .NET 8
- Windows Forms
- SQLite
- Microsoft.Data.Sqlite

---

## Estructura del proyecto

ZERNYX-Cloud-Control/
│
├── README.md
├── crear-exe.bat
├── limpiar.bat
│
├── src/
│   └── ZERNYX.CloudControl/
│       ├── ZERNYX.CloudControl.csproj
│       ├── Program.cs
│       │
│       ├── Forms/
│       │   ├── MainForm.cs
│       │   ├── DashboardForm.cs
│       │   ├── ResourcesForm.cs
│       │   ├── CostsForm.cs
│       │   ├── AuditForm.cs
│       │   ├── ReportsForm.cs
│       │   └── SettingsForm.cs
│       │
│       ├── Controls/
│       │   ├── StatCard.cs
│       │   ├── AlertCard.cs
│       │   ├── SidebarButton.cs
│       │   └── EmptyStatePanel.cs
│       │
│       ├── Models/
│       │   ├── CloudResource.cs
│       │   ├── CostEntry.cs
│       │   ├── AuditFinding.cs
│       │   ├── CompanySettings.cs
│       │   └── DashboardStats.cs
│       │
│       ├── Services/
│       │   ├── DatabaseService.cs
│       │   ├── ResourceService.cs
│       │   ├── CostService.cs
│       │   ├── AuditService.cs
│       │   ├── ReportService.cs
│       │   ├── CsvExportService.cs
│       │   ├── SettingsService.cs
│       │   └── SeedService.cs
│       │
│       ├── Helpers/
│       │   ├── MoneyHelper.cs
│       │   ├── DateHelper.cs
│       │   ├── FileHelper.cs
│       │   ├── UiHelper.cs
│       │   └── ValidationHelper.cs
│       │
│       ├── Theme/
│       │   ├── AppColors.cs
│       │   ├── AppFonts.cs
│       │   └── AppTheme.cs
│       │
│       └── Reports/
│
└── publish/

---

## Requisitos para desarrollo

Para compilar el proyecto se necesita:

- Windows 10 o superior.
- .NET SDK 8 o superior.
- Visual Studio 2022 o Visual Studio Code.
- Acceso a terminal CMD o PowerShell.

Verificar instalación de .NET:

dotnet --version

---

## Ejecutar en modo desarrollo

Desde la raíz del proyecto:

dotnet run --project src\ZERNYX.CloudControl\ZERNYX.CloudControl.csproj

---

## Compilar el proyecto

dotnet build src\ZERNYX.CloudControl\ZERNYX.CloudControl.csproj

---

## Limpiar el proyecto

Ejecutar:

limpiar.bat

Este archivo elimina:

- Carpetas bin.
- Carpetas obj.
- Carpeta publish.
- Archivos temporales.
- Logs.
- Archivos .bak.
- Archivos .user.

---

## Crear EXE portable

Ejecutar:

crear-exe.bat

El sistema generará la carpeta:

publish/

Dentro estará el ejecutable:

ZERNYX.CloudControl.exe

También se genera un archivo auxiliar:

iniciar-zernyx-cloud-control.bat

---

## Base de datos

La aplicación utiliza SQLite local.

La base se crea automáticamente al iniciar el sistema en la carpeta de datos local del usuario:

%LOCALAPPDATA%\ZERNYX\CloudControl\cloud-control.db

Esto permite que el EXE sea portable, pero que los datos se mantengan por usuario en Windows.

---

## Datos iniciales

Al iniciar por primera vez, el sistema carga datos de ejemplo:

- VM ERP Producción.
- Storage de backups.
- Base SQL de clientes.
- App Service de intranet.
- VM legacy sin uso.
- Costos estimados.
- Hallazgos de auditoría iniciales.

Estos datos sirven para visualizar rápidamente el funcionamiento de la herramienta.

---

## Caso de uso comercial

ZERNYX Cloud Control puede usarse como herramienta para ofrecer servicios de:

- Auditoría cloud.
- Control de costos Azure.
- Optimización mensual.
- Reportes ejecutivos para gerencia.
- Consultoría IT para pymes.
- Seguimiento de recursos activos.
- Detección de recursos abandonados.

---

## Propuesta de valor

Muchas empresas tienen servicios cloud activos sin una visión clara de:

- Cuánto gastan.
- Qué recursos están activos.
- Qué recursos no tienen responsable.
- Qué servicios podrían apagarse.
- Qué costos superan los umbrales previstos.
- Qué oportunidades de ahorro existen.

ZERNYX Cloud Control transforma esa información en un panel simple, auditable y accionable.

---

## Roadmap sugerido

### Versión 1

- Dashboard.
- Recursos.
- Costos.
- Auditoría.
- Reportes TXT.
- Exportación CSV.
- Configuración local.

### Versión 2

- Gráficos de costos.
- Comparativa mensual.
- Filtros avanzados.
- Importación CSV desde Azure.
- Exportación PDF.
- Modo multi-cliente.

### Versión 3

- Integración con Azure Cost Management API.
- Lectura real de recursos Azure.
- Alertas automáticas por email.
- Historial de auditorías.
- Panel de ahorro acumulado.

### Versión 4

- Versión web.
- Multiusuario.
- Roles y permisos.
- Dashboard para consultoras.
- Administración de múltiples clientes.

---

## Seguridad

La versión actual trabaja de forma local y no requiere credenciales de Azure.

Para futuras integraciones con Azure API se recomienda:

- No guardar secretos en texto plano.
- Usar variables de entorno.
- Usar Azure App Registration.
- Usar permisos mínimos necesarios.
- Implementar cifrado local para credenciales.
- Separar datos por cliente.

---

## Comandos útiles

Restaurar paquetes:

dotnet restore src\ZERNYX.CloudControl\ZERNYX.CloudControl.csproj

Compilar:

dotnet build src\ZERNYX.CloudControl\ZERNYX.CloudControl.csproj -c Release

Ejecutar:

dotnet run --project src\ZERNYX.CloudControl\ZERNYX.CloudControl.csproj

Publicar manualmente:

dotnet publish src\ZERNYX.CloudControl\ZERNYX.CloudControl.csproj -c Release -r win-x64 --self-contained true --output publish /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:EnableCompressionInSingleFile=true

---

## Autor

Desarrollo realizado por Matias Frutos a través de ZERNYX.

---

## Nombre del producto

ZERNYX Cloud Control
Azure Cost Watcher para pymes

---

## Licencia

Uso privado, educativo o comercial según criterio del autor.

---

## Estado del proyecto

MVP funcional de escritorio.

Incluye:

- Interfaz gráfica.
- Base de datos local.
- CRUD inicial.
- Auditoría automática.
- Reportes.
- Exportaciones.
- Publicación como EXE portable.

---

## Nota final

Este proyecto está pensado para convertir una necesidad real de muchas pymes en una herramienta concreta: controlar costos cloud, ordenar recursos y detectar oportunidades de ahorro sin depender inicialmente de integraciones complejas.

Primero control. Después automatización. Después producto escalable.