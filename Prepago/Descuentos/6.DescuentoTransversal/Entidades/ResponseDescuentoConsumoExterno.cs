namespace _6.DescuentoTransversal.Entidades
{
    public class ResponseDescuentoConsumoExterno
    {
        public DateTime FechaCambio { get; set; }
        public DateTime? FechaVigencia { get; set; }
        public string? Acta { get; set; }
        public List<ResponseDetalleConcepto> Conceptos { get; set; } = [];
    }

    public class ResponseDetalleConcepto
    {
        public string CodigoConcepto { get; set; } = string.Empty;
        public decimal Porcentaje { get; set; }
        public string NombreConcepto { get; set; }
    }
}
