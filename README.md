# IRB TECH

Sistema de gestión para una tienda de teléfonos móviles: inventario por IMEI, ventas con descuentos e ITBIS, y garantías. Proyecto final de la asignatura ISW-123 (UCE).

- **Autor:** Ismanol Derny Rodríguez Batista
- **Matrícula:** [2024-3437]
- **Sección:** [50]
- **Repositorio:** https://github.com/ismanolrb09-lab/IRB-TECH

## Qué hace

IRB TECH reemplaza el control manual de una tienda de celulares. Permite:

- Registrar equipos nuevos y usados, identificados por su IMEI único.
- Registrar clientes con cédula y teléfono validados.
- Vender uno o varios equipos en una sola factura, con descuentos e ITBIS calculados automáticamente.
- Consultar las garantías vigentes de cada venta.
- Generar reportes y exportarlos a un archivo de texto con barra de progreso.
- Guardar una bitácora de las acciones importantes (login, ventas, altas y bajas).

## Tecnología

- C# 9, Windows Forms, .NET Framework 4.7.2
- SQL Server (base de datos `IRBTech`)
- Visual Studio 2019 o superior

## Estructura de la solución

| Proyecto | Función |
| --- | --- |
| `IRB TECH` | Formularios (interfaz de usuario) |
| `IRB_TECH.Negocio` | Reglas de negocio y servicios |
| `IRB_TECH.Datos` | Acceso a SQL Server (repositorios) |
| `IRB_TECH.Compartidos` | Modelos y utilidades usados por todas las capas |

`Compartidos` es un proyecto aparte para evitar una referencia circular: Negocio usa Datos, y Datos necesita las clases `Equipo` y `Cliente`.

## Cómo ejecutarlo

1. Abre SQL Server Management Studio y ejecuta `script_bd.sql` para crear la base de datos `IRBTech`, las tablas y el usuario inicial.
2. Verifica la cadena de conexión en la clase `Conexion` (por defecto: `Server=.;Database=IRBTech;Trusted_Connection=True;`). Ajústala si tu servidor tiene otro nombre.
3. Abre la solución en Visual Studio, compila (Ctrl+Shift+B) y ejecuta con F5.
4. Inicia sesión con:
   - **Usuario:** `admin`
   - **Clave:** `Admin123`

## Reglas del negocio

1. El IMEI debe tener exactamente 15 dígitos y no puede repetirse.
2. La cédula debe tener 11 dígitos y ser única; el teléfono, 10 dígitos.
3. El precio y el almacenamiento deben ser mayores que cero.
4. Solo se pueden vender o eliminar equipos con estado Disponible.
5. Descuento: 5% si el pago es de contado, y 10% adicional si la venta lleva 2 o más equipos. Se suman (máximo 15%).
6. El ITBIS es 18% y se calcula sobre (subtotal − descuento).
7. Garantía: 6 meses para equipos nuevos y 3 meses para usados.

## Dónde está cada requisito

| Requisito | Archivo y método |
| --- | --- |
| if / switch | `CajaServicio.DescribirPago` (switch clásico) |
| Switch expression con patrones | `CajaServicio.PorcentajeDescuento` (patrón `>= 2`) |
| Ciclos con List y Dictionary | `InventarioServicio.ResumenPorMarca`, `Inventario.Filtrar` |
| Evento propio `EventHandler<T>` | `CajaServicio.VentaRegistrada` con `VentaRegistradaEventArgs` |
| Dos suscriptores del evento | Formulario de ventas y bitácora [verificar nombres] |
| Delegados y lambdas para filtrar | `Inventario.Filtrar(Predicate<Equipo>)`, `InventarioServicio.Buscar` |
| async / await con barra de progreso | `ExportacionServicio.ExportarInventarioAsync`, `FrmReportes.btnExportar_Click` |
| Excepción propia | `ImeiInvalidoException`, `VentaInvalidaException`, `EquipoNoDisponibleException` [verificar lista] |
| try/catch específicos | Repositorios, `FrmVentas`, `FrmEquipos`, exportación |
| Enum | Estado del equipo (Disponible, Vendido…) [verificar nombre] |
| Record | `Cliente`, `Factura`, `GarantiaInfo` en `Registros.cs` |
| Genérico | `IRepositorio<T>` |
| Dos métodos de extensión | `Extensiones.cs` (`ToDinero`, `TieneSoloDigitos`, `EsImeiValido`, `ContieneIgnorandoCase`) |
| Clase base abstracta y dos hijas | `Equipo` → `CelularNuevo`, `CelularUsado` |
| Interfaz propia | `IGarantizable` |
| Propiedades validadas | Setters de `Imei`, `Precio` y `Almacenamiento` en `Equipo` |
| IComparable | `Equipo.CompareTo` (ordena por precio) |
| IEnumerable | `Inventario : IEnumerable<Equipo>` |
| Atributo propio con reflexión | `ReporteableAttribute`, `ReporteServicio` (`GetProperties`, `GetCustomAttributes`) |
| Reporte con StringBuilder y es-DO | `ReporteServicio` |
| Búsqueda sin distinguir mayúsculas | `Extensiones.ContieneIgnorandoCase` |
