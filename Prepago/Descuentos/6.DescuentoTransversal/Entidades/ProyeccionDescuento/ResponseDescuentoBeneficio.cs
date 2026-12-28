namespace _6.DescuentoTransversal.Entidades.ProyeccionDescuento
{
    public class ResponseDescuentoBeneficio
    {
        public DateTime FechaInicioPeriodo { get; set; }
        public DateTime FechaFinPeriodo { get; set; }
        public int TotalEnviosRealizados { get; set; }
        public int? EnviosFaltantesSiguienteRango { get; set; }
        public int? SiguienteDescuento { get; set; }
        public List<RangoDescuento> RangosDisponibles { get; set; } = [];
    }
}
