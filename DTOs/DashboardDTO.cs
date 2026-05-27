namespace InventarioAPI.DTOs
{
    public class DashboardDTO
    {
        public string NombreDepartamento { get; set; } = string.Empty;
        public int TotalActivos { get; set; }
        public int TotalMobiliario { get; set; }
        public int TotalEquipos { get; set; }
        public int TotalArchivos { get; set; }
        public int ActivosDefectuosos { get; set; }
        public int TotalDisponibles { get; set; }
        public int TotalEnUso { get; set; }
        public int TotalMantenimiento { get; set; }
        public int TotalDanados { get; set; }
        public int TotalExtraviados { get; set; }
        public List<MovimientoRecienteDTO> UltimosMovimientos { get; set; } = new List<MovimientoRecienteDTO>();
    }
}
