# Proyecto_Final_Apl1
# GoldCrew — Sistema de Gestión de Inventario y Almacén (`Proyecto_Final_Apl1`)

**GoldCrew** es una aplicación web desarrollada en **.NET 11 (Blazor)** y **SQL Server** orientada a digitalizar, automatizar y controlar de manera integral las operaciones del área de inventario y almacén de **Gold Club Tenares**.

El sistema sustituye los registros manuales en papel por un flujo centralizado y trazable: gestión de catálogo de productos, proveedores, órdenes de compra, entradas de mercancía, órdenes de preparación, notas de despacho, informes de baja, reportes de incidentes, alertas por nivel mínimo y control de caducidades.

---

## Credenciales de acceso:

Para ingresar al sistema y evaluar todos los módulos, utilice las siguientes credenciales de administrador:

| Campo | Valor |
| :--- | :--- |
| **Usuario** | `admin` |
| **Contraseña** | `1234` |

> **Nota de datos de prueba:** Cada opción de registro del sistema cuenta con un mínimo de **5 registros reales** previamente digitados y validados para facilitar las pruebas de consulta, edición, eliminación y generación de reportes.

---

## Integrantes del Grupo

* **Josmery Bueno Castillo (1000-44445)**
* **Felipe Elian Diaz (2023-0717)**

---

## Arquitectura y cumplimiento técnico

La solución está estructurada siguiendo una arquitectura en capas (`RegistroInventario`, `RegistroInventario.Data`, `RegistroInventario.Services`, `RegistroInventario.Shared` y `RegistroInventario.Tests`) cumpliendo con los estándares técnicos establecidos:

* **Framework y Base de Datos:** .NET 11 (`net11.0`), Blazor Web App, Entity Framework Core y SQL Server.
* **Patrón de Servicios (`IServiceResult`):** Todos los servicios de negocio implementan/heredan de `IServiceResult`, garantizando respuestas estandarizadas, control de excepciones y mensajes de validación claros por módulo y campo.
* **Operaciones CRUD y Validaciones:** Todos los registros permiten **crear, consultar, modificar y eliminar** (con validación de campos obligatorios, prevención de códigos duplicados y verificación de stock disponible antes de registrar salidas).
* **Formato de Fechas:** Todas las vistas, formularios, consultas y reportes utilizan el formato corto **`dd/MM/yyyy`**.
* **Consultas con Filtros Combinados:** Cada registro dispone de su propia pantalla de consulta. Todos los módulos que manejan fechas permiten filtrar por **rango de fechas (`Desde` – `Hasta`)** en combinación con los demás criterios de búsqueda (código, producto, proveedor, estado o responsable).
* **Reportes:** Cada consulta y módulo de registro permite generar y exportar/imprimir su reporte correspondiente.
* **Pruebas Unitarias (`xUnit`):** El proyecto `RegistroInventario.Tests` contiene pruebas unitarias para cada clase de la capa `Services`, validando casos de éxito, reglas de negocio, actualización de stock y manejo de errores.

---

## Estructura de Registros (6 Simples + 2 Master-Detail = 8 Registros)

### 1. Registros Simples (Mínimo 6)
1. **Productos:** Gestión del catálogo (código, nombre, categoría, proveedor, precio de compra, precio de venta, unidad de medida, stock actual y stock mínimo).
2. **Proveedores:** Registro y administración de suplidores del almacén.
3. **Ubicaciones en Almacén:** Control de espacios físicos disponibles y asignación de productos por estantería/zona.
4. **Reporte de Incidentes:** Registro de mercancía dañada, diferencias físicas o novedades detectadas en recepción/almacén (fecha de guía, número de guía, producto, cantidad afectada, descripción técnica y responsable).
5. **Informe de Baja de Inventario:** Registro de salidas definitivas por vencimiento, deterioro o mermas, descontando automáticamente las existencias del inventario.
6. **Gestión de Tareas y Caducidades:** Control preventivo de fechas de vencimiento, revisiones programadas de almacén y alertas por nivel mínimo de stock.

### 2. Registros Master-Detail con Afectación a Tercera Tabla (Mínimo 2)
1. **Órdenes de Compra / Entradas de Mercancía (Maestro – Detalle):**
   * *Cabecera:* Número de orden/entrada, proveedor, fecha (`dd/MM/yyyy`), estado y responsable.
   * *Detalle:* Líneas de productos recibidos, cantidades, lotes y fechas de vencimiento.
   * *Tercera tabla afectada:* Actualiza automáticamente el inventario/existencias en la tabla de **Productos** (e historial de movimientos).
2. **Órdenes de Preparación / Notas de Despacho (Maestro – Detalle):**
   * *Cabecera:* Número de despacho/orden, fecha de emisión (`dd/MM/yyyy`), destinatario, dirección de entrega y encargado.
   * *Detalle:* Productos solicitados/despachados y cantidades retiradas.
   * *Tercera tabla afectada:* Descuenta automáticamente las existencias disponibles en la tabla de **Productos**, validando que la cantidad despachada no exceda el stock actual.

---

## Mini Manual de Usuario

### 1. Inicio de sesión
1. Ejecute la aplicación y acceda a la pantalla **Acceso al Sistema**.
2. Ingrese el usuario **`admin`** y la contraseña **`1234`**.
3. Haga clic en **Iniciar Sesión**. Si las credenciales son válidas, ingresará al panel principal (*Dashboard*).

### 2. Panel Principal (Dashboard)
* Muestra el estado general del inventario (porcentaje de nivel de stock actual, productos próximos a vencer, total de productos registrados y movimientos de los últimos 30 días).
* Incluye accesos rápidos hacia **Registrar entrada de producto**, **Preparar despacho**, **Registrar salida** y visualización de alertas activas.

### 3. Gestión de Productos y Proveedores
1. Diríjase al menú **Inventario** y seleccione **Productos** (o **Crear nuevo producto**).
2. Complete los datos obligatorios (nombre, código único, proveedor, unidad de medida, precios, stock inicial y stock mínimo) y presione **Confirmar**.
3. Desde la consulta de productos puede filtrar registros, editar información, eliminar registros o generar el reporte del catálogo.

### 4. Abastecimiento y entradas de mercancía
1. Acceda al módulo de **Órdenes de Compra / Entradas**.
2. Seleccione el proveedor, la fecha (`dd/MM/yyyy`) y agregue uno o varios productos al detalle con sus cantidades y fecha de vencimiento.
3. Al confirmar el registro, el sistema guarda el maestro-detalle y suma automáticamente las cantidades al stock de cada producto.

### 5. Órdenes de Preparación y Notas de Despacho (Salidas)
1. Vaya a **Documentos** -> **Orden de Preparación** o **Nota de Despacho**.
2. Complete los datos de entrega (número de orden, destinatario, dirección, fecha `dd/MM/yyyy` y encargado) y agregue los productos a despachar en el detalle.
3. El sistema valida que exista stock suficiente; al confirmar, genera el documento y descuenta las unidades del inventario.

### 6. Reportes de Incidentes e Informes de Baja
* **Reporte de Incidentes:** En **Documentos -> Reporte de Incidentes**, documente productos dañados o faltantes indicando número de guía, fecha (`dd/MM/yyyy`), producto, cantidad y descripción del problema.
* **Informe de Baja:** En **Documentos -> Informe de Baja**, registre productos vencidos o deteriorados; al guardar, el sistema descuenta la cantidad retirada del stock y conserva el historial para auditoría.

### 7. Consultas, Filtros por Fecha y Reportes
1. En cada módulo de consulta, utilice el filtro de **Fecha Desde** y **Fecha Hasta** (`dd/MM/yyyy`) junto con los filtros por texto, código o estado.
2. Presione **Buscar** para visualizar los resultados filtrados y utilice el botón **Imprimir / Generar Reporte** para obtener el documento consolidado.

---

## Instalación y Ejecución Local

### Requisitos Previos
* [.NET 11 SDK](https://dotnet.microsoft.com/download)
* SQL Server / SQL Server LocalDB
* Visual Studio 2026 (o superior) / VS Code

### Pasos para Ejecutar el Proyecto
1. **Clonar el repositorio:**
   ```bash
   git clone [https://github.com/elianalmanzar98-alt/PROG-APLICADA.git](https://github.com/elianalmanzar98-alt/PROG-APLICADA.git)
   cd Proyecto_Final_Apl1
