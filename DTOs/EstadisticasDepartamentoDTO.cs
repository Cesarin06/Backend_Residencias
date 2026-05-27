namespace InventarioAPI.DTOs
{
    public class EstadisticasDepartamentoDTO
    {
        public int DepartamentoId { get; set; }
        public string NombreDepartamento { get; set; } = string.Empty;
        public int TotalActivos { get; set; }
        public int Activos { get; set; }
        public int Mantenimiento { get; set; }
        public int Defectuoso { get; set; }
        public int Extraviado { get; set; }
    }
}
