namespace _6.SaldosTransversal.Entidades
{
    public class ResponseDescuento
    {
        public DateTime FechaCambio { get; set; }
        public string? Acta { get; set; }
        public List<ResponseDetalleConcepto> Conceptos { get; set; } = [];
    }
    public class ResponseDetalleConcepto
    {
        public string CodigoConcepto { get; set; } = string.Empty;
        public string NombreConcepto { get; set; } = string.Empty; 
        public decimal Porcentaje { get; set; }
    }
}
