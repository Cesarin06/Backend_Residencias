using ClosedXML.Excel;
using InventarioAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services
{
    public class ReportesService
    {
        private readonly InventarioContext _context;
        private readonly ILogger<ReportesService> _logger;

        public ReportesService(InventarioContext context, ILogger<ReportesService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Genera un archivo Excel con los activos filtrados
        /// </summary>
        public async Task<byte[]> GenerarReporteActivosAsync(int? departamentoId, string? tipoActivo, string? estado)
        {
            try
            {
                var queryBase = _context.Articulos
                    .Include(a => a.Categoria)
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Ubicacion)
                    .Include(a => a.Departamento)
                    .AsQueryable();

                // Filtrar por departamento si se especifica
                if (departamentoId.HasValue)
                {
                    queryBase = queryBase.Where(a => a.departamento_id == departamentoId.Value);
                }

                // Filtrar por tipo de activo (categoría)
                if (!string.IsNullOrWhiteSpace(tipoActivo) && tipoActivo != "Todos")
                {
                    queryBase = queryBase.Where(a => a.Categoria!.nombre == tipoActivo);
                }

                // Filtrar por estado
                if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
                {
                    queryBase = queryBase.Where(a => a.EstadoArticulo!.nombre == estado);
                }

                var articulos = await queryBase
                    .OrderBy(a => a.Departamento!.nombre)
                    .ThenBy(a => a.nombre)
                    .ToListAsync();

                // Crear libro Excel
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Activos");

                // Establecer columnas
                worksheet.Column(1).Width = 15;
                worksheet.Column(2).Width = 30;
                worksheet.Column(3).Width = 50;
                worksheet.Column(4).Width = 20;
                worksheet.Column(5).Width = 20;
                worksheet.Column(6).Width = 20;
                worksheet.Column(7).Width = 25;
                worksheet.Column(8).Width = 20;
                worksheet.Column(9).Width = 15;

                // Encabezados
                var headerRow = worksheet.Row(1);
                headerRow.Cell(1).Value = "N° Inventario";
                headerRow.Cell(2).Value = "Nombre";
                headerRow.Cell(3).Value = "Descripción";
                headerRow.Cell(4).Value = "Número de Serie";
                headerRow.Cell(5).Value = "Categoría";
                headerRow.Cell(6).Value = "Estado";
                headerRow.Cell(7).Value = "Ubicación";
                headerRow.Cell(8).Value = "Departamento";
                headerRow.Cell(9).Value = "Cantidad";

                // Estilos del encabezado
                var headerStyle = headerRow.Style;
                headerStyle.Font.Bold = true;
                headerStyle.Fill.BackgroundColor = XLColor.LightGray;
                headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerStyle.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Agregar datos
                int rowNumber = 2;
                foreach (var articulo in articulos)
                {
                    var row = worksheet.Row(rowNumber);
                    row.Cell(1).Value = $"INV-{articulo.articulo_id:D6}";
                    row.Cell(2).Value = articulo.nombre;
                    row.Cell(3).Value = articulo.descripcion ?? "";
                    row.Cell(4).Value = articulo.numero_serie ?? "";
                    row.Cell(5).Value = articulo.Categoria?.nombre ?? "";
                    row.Cell(6).Value = articulo.EstadoArticulo?.nombre ?? "";
                    row.Cell(7).Value = articulo.Ubicacion?.nombre ?? "";
                    row.Cell(8).Value = articulo.Departamento?.nombre ?? "";
                    row.Cell(9).Value = articulo.cantidad;

                    rowNumber++;
                }

                // Agregar resumen al final
                var resumenRow = worksheet.Row(rowNumber + 1);
                resumenRow.Cell(1).Value = "TOTAL DE ACTIVOS:";
                resumenRow.Cell(2).Value = articulos.Count;
                resumenRow.Style.Font.Bold = true;

                // Convertir a byte array
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al generar reporte de activos: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Genera un archivo Excel con los movimientos filtrados
        /// </summary>
        public async Task<byte[]> GenerarReporteMovimientosAsync(int? departamentoId, string? tipoMovimiento, string? estado)
        {
            try
            {
                var queryBase = _context.MovimientosInventario
                    .Include(m => m.Articulo)
                    .Include(m => m.Usuario)
                    .AsQueryable();

                // Filtrar por departamento si se especifica
                if (departamentoId.HasValue)
                {
                    queryBase = queryBase.Where(m => m.Articulo!.departamento_id == departamentoId.Value);
                }

                // Filtrar por tipo de movimiento
                if (!string.IsNullOrWhiteSpace(tipoMovimiento) && tipoMovimiento != "Todos los tipos")
                {
                    queryBase = queryBase.Where(m => m.tipo_movimiento == tipoMovimiento);
                }

                // Filtrar por estado
                if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
                {
                    queryBase = queryBase.Where(m => m.estado_movimiento == estado);
                }

                var movimientos = await queryBase
                    .OrderByDescending(m => m.fecha_movimiento)
                    .ToListAsync();

                // Crear libro Excel
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Movimientos");

                // Establecer columnas
                worksheet.Column(1).Width = 15;
                worksheet.Column(2).Width = 15;
                worksheet.Column(3).Width = 30;
                worksheet.Column(4).Width = 20;
                worksheet.Column(5).Width = 12;
                worksheet.Column(6).Width = 15;
                worksheet.Column(7).Width = 20;
                worksheet.Column(8).Width = 50;
                worksheet.Column(9).Width = 15;

                // Encabezados
                var headerRow = worksheet.Row(1);
                headerRow.Cell(1).Value = "N° Movimiento";
                headerRow.Cell(2).Value = "Fecha";
                headerRow.Cell(3).Value = "Producto";
                headerRow.Cell(4).Value = "Tipo Movimiento";
                headerRow.Cell(5).Value = "Cantidad";
                headerRow.Cell(6).Value = "Stock Result.";
                headerRow.Cell(7).Value = "Usuario";
                headerRow.Cell(8).Value = "Observaciones";
                headerRow.Cell(9).Value = "Estado";

                // Estilos del encabezado
                var headerStyle = headerRow.Style;
                headerStyle.Font.Bold = true;
                headerStyle.Fill.BackgroundColor = XLColor.LightGray;
                headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerStyle.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Agregar datos
                int rowNumber = 2;
                foreach (var movimiento in movimientos)
                {
                    var row = worksheet.Row(rowNumber);
                    row.Cell(1).Value = $"MOV-{movimiento.movimiento_id:D6}";
                    row.Cell(2).Value = movimiento.fecha_movimiento.ToString("dd/MM/yyyy");
                    row.Cell(3).Value = movimiento.Articulo?.nombre ?? "";
                    row.Cell(4).Value = movimiento.tipo_movimiento;
                    row.Cell(5).Value = movimiento.cantidad;
                    row.Cell(6).Value = movimiento.stock_resultante ?? 0;
                    row.Cell(7).Value = movimiento.Usuario?.nombre ?? "";
                    row.Cell(8).Value = movimiento.observaciones ?? "";
                    row.Cell(9).Value = movimiento.estado_movimiento;

                    rowNumber++;
                }

                // Agregar resumen al final
                var resumenRow = worksheet.Row(rowNumber + 1);
                resumenRow.Cell(1).Value = "TOTAL DE MOVIMIENTOS:";
                resumenRow.Cell(2).Value = movimientos.Count;
                resumenRow.Style.Font.Bold = true;

                // Convertir a byte array
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al generar reporte de movimientos: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Genera un reporte general con estadísticas
        /// </summary>
        public async Task<byte[]> GenerarReporteGeneralAsync(int? departamentoId)
        {
            try
            {
                var queryBase = _context.Articulos
                    .Include(a => a.Categoria)
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Departamento)
                    .AsQueryable();

                if (departamentoId.HasValue)
                {
                    queryBase = queryBase.Where(a => a.departamento_id == departamentoId.Value);
                }

                var articulos = await queryBase.ToListAsync();

                // Crear libro Excel
                var workbook = new XLWorkbook();

                // Hoja 1: Resumen General
                var summarySheet = workbook.Worksheets.Add("Resumen");

                int row = 1;
                var titleStyle = summarySheet.Row(row).Style;
                titleStyle.Font.Bold = true;
                titleStyle.Font.FontSize = 14;
                summarySheet.Row(row).Cell(1).Value = "REPORTE GENERAL DE INVENTARIO";
                row += 2;

                // Estadísticas por categoría
                summarySheet.Row(row).Cell(1).Value = "Estadísticas por Categoría";
                summarySheet.Row(row).Style.Font.Bold = true;
                row++;

                var categorias = articulos.GroupBy(a => a.Categoria?.nombre ?? "Sin categoría");
                foreach (var cat in categorias)
                {
                    summarySheet.Row(row).Cell(1).Value = cat.Key;
                    summarySheet.Row(row).Cell(2).Value = cat.Count();
                    row++;
                }

                row += 2;

                // Estadísticas por estado
                summarySheet.Row(row).Cell(1).Value = "Estadísticas por Estado";
                summarySheet.Row(row).Style.Font.Bold = true;
                row++;

                var estados = articulos.GroupBy(a => a.EstadoArticulo?.nombre ?? "Sin estado");
                foreach (var est in estados)
                {
                    summarySheet.Row(row).Cell(1).Value = est.Key;
                    summarySheet.Row(row).Cell(2).Value = est.Count();
                    row++;
                }

                row += 2;

                // Estadísticas por departamento
                if (!departamentoId.HasValue)
                {
                    summarySheet.Row(row).Cell(1).Value = "Estadísticas por Departamento";
                    summarySheet.Row(row).Style.Font.Bold = true;
                    row++;

                    var departamentos = articulos.GroupBy(a => a.Departamento?.nombre ?? "Sin departamento");
                    foreach (var dept in departamentos)
                    {
                        summarySheet.Row(row).Cell(1).Value = dept.Key;
                        summarySheet.Row(row).Cell(2).Value = dept.Count();
                        row++;
                    }
                }

                // Convertir a byte array
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al generar reporte general: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Genera un reporte completo con activos y movimientos
        /// </summary>
        public async Task<byte[]> GenerarReporteAmbosAsync(int? departamentoId, string? tipoActivo, string? estado)
        {
            try
            {
                var workbook = new XLWorkbook();

                // Hoja 1: Activos
                var activosSheet = workbook.Worksheets.Add("Activos");

                var queryActivos = _context.Articulos
                    .Include(a => a.Categoria)
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Ubicacion)
                    .Include(a => a.Departamento)
                    .AsQueryable();

                if (departamentoId.HasValue)
                {
                    queryActivos = queryActivos.Where(a => a.departamento_id == departamentoId.Value);
                }

                if (!string.IsNullOrWhiteSpace(tipoActivo) && tipoActivo != "Todos")
                {
                    queryActivos = queryActivos.Where(a => a.Categoria!.nombre == tipoActivo);
                }

                if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
                {
                    queryActivos = queryActivos.Where(a => a.EstadoArticulo!.nombre == estado);
                }

                var articulos = await queryActivos
                    .OrderBy(a => a.Departamento!.nombre)
                    .ThenBy(a => a.nombre)
                    .ToListAsync();

                // Configurar columnas de activos
                activosSheet.Column(1).Width = 15;
                activosSheet.Column(2).Width = 30;
                activosSheet.Column(3).Width = 50;
                activosSheet.Column(4).Width = 20;
                activosSheet.Column(5).Width = 20;
                activosSheet.Column(6).Width = 20;
                activosSheet.Column(7).Width = 25;
                activosSheet.Column(8).Width = 20;
                activosSheet.Column(9).Width = 15;

                // Encabezados de activos
                var headerRow = activosSheet.Row(1);
                headerRow.Cell(1).Value = "N° Inventario";
                headerRow.Cell(2).Value = "Nombre";
                headerRow.Cell(3).Value = "Descripción";
                headerRow.Cell(4).Value = "Número de Serie";
                headerRow.Cell(5).Value = "Categoría";
                headerRow.Cell(6).Value = "Estado";
                headerRow.Cell(7).Value = "Ubicación";
                headerRow.Cell(8).Value = "Departamento";
                headerRow.Cell(9).Value = "Cantidad";

                var headerStyle = headerRow.Style;
                headerStyle.Font.Bold = true;
                headerStyle.Fill.BackgroundColor = XLColor.LightGray;
                headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerStyle.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                int rowNumber = 2;
                foreach (var articulo in articulos)
                {
                    var row = activosSheet.Row(rowNumber);
                    row.Cell(1).Value = $"INV-{articulo.articulo_id:D6}";
                    row.Cell(2).Value = articulo.nombre;
                    row.Cell(3).Value = articulo.descripcion ?? "";
                    row.Cell(4).Value = articulo.numero_serie ?? "";
                    row.Cell(5).Value = articulo.Categoria?.nombre ?? "";
                    row.Cell(6).Value = articulo.EstadoArticulo?.nombre ?? "";
                    row.Cell(7).Value = articulo.Ubicacion?.nombre ?? "";
                    row.Cell(8).Value = articulo.Departamento?.nombre ?? "";
                    row.Cell(9).Value = articulo.cantidad;
                    rowNumber++;
                }

                var resumenRow = activosSheet.Row(rowNumber + 1);
                resumenRow.Cell(1).Value = "TOTAL DE ACTIVOS:";
                resumenRow.Cell(2).Value = articulos.Count;
                resumenRow.Style.Font.Bold = true;

                // Hoja 2: Movimientos
                var movimientosSheet = workbook.Worksheets.Add("Movimientos");

                var queryMovimientos = _context.MovimientosInventario
                    .Include(m => m.Articulo)
                    .Include(m => m.Usuario)
                    .AsQueryable();

                if (departamentoId.HasValue)
                {
                    queryMovimientos = queryMovimientos.Where(m => m.Articulo!.departamento_id == departamentoId.Value);
                }

                if (!string.IsNullOrWhiteSpace(tipoActivo) && tipoActivo != "Todos")
                {
                    queryMovimientos = queryMovimientos.Where(m => m.Articulo!.Categoria!.nombre == tipoActivo);
                }

                if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
                {
                    queryMovimientos = queryMovimientos.Where(m => m.Articulo!.EstadoArticulo!.nombre == estado);
                }

                var movimientos = await queryMovimientos
                    .OrderByDescending(m => m.fecha_movimiento)
                    .ToListAsync();

                // Configurar columnas de movimientos
                movimientosSheet.Column(1).Width = 15;
                movimientosSheet.Column(2).Width = 15;
                movimientosSheet.Column(3).Width = 30;
                movimientosSheet.Column(4).Width = 20;
                movimientosSheet.Column(5).Width = 12;
                movimientosSheet.Column(6).Width = 15;
                movimientosSheet.Column(7).Width = 20;
                movimientosSheet.Column(8).Width = 50;
                movimientosSheet.Column(9).Width = 15;

                // Encabezados de movimientos
                var headerRowMov = movimientosSheet.Row(1);
                headerRowMov.Cell(1).Value = "N° Movimiento";
                headerRowMov.Cell(2).Value = "Fecha";
                headerRowMov.Cell(3).Value = "Producto";
                headerRowMov.Cell(4).Value = "Tipo Movimiento";
                headerRowMov.Cell(5).Value = "Cantidad";
                headerRowMov.Cell(6).Value = "Stock Result.";
                headerRowMov.Cell(7).Value = "Usuario";
                headerRowMov.Cell(8).Value = "Observaciones";
                headerRowMov.Cell(9).Value = "Estado";

                var headerStyleMov = headerRowMov.Style;
                headerStyleMov.Font.Bold = true;
                headerStyleMov.Fill.BackgroundColor = XLColor.LightGray;
                headerStyleMov.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerStyleMov.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                int rowNumberMov = 2;
                foreach (var movimiento in movimientos)
                {
                    var row = movimientosSheet.Row(rowNumberMov);
                    row.Cell(1).Value = $"MOV-{movimiento.movimiento_id:D6}";
                    row.Cell(2).Value = movimiento.fecha_movimiento.ToString("dd/MM/yyyy");
                    row.Cell(3).Value = movimiento.Articulo?.nombre ?? "";
                    row.Cell(4).Value = movimiento.tipo_movimiento;
                    row.Cell(5).Value = movimiento.cantidad;
                    row.Cell(6).Value = movimiento.stock_resultante ?? 0;
                    row.Cell(7).Value = movimiento.Usuario?.nombre ?? "";
                    row.Cell(8).Value = movimiento.observaciones ?? "";
                    row.Cell(9).Value = movimiento.estado_movimiento;
                    rowNumberMov++;
                }

                var resumenRowMov = movimientosSheet.Row(rowNumberMov + 1);
                resumenRowMov.Cell(1).Value = "TOTAL DE MOVIMIENTOS:";
                resumenRowMov.Cell(2).Value = movimientos.Count;
                resumenRowMov.Style.Font.Bold = true;

                // Convertir a byte array
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al generar reporte completo: {ex.Message}");
                throw;
            }
        }
    }
}