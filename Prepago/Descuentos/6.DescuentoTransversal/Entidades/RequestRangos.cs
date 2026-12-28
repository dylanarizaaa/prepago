namespace _6.DescuentoTransversal.Entidades
{
    public class RequestRangos
    {
        public int RangoDesde { get; set; }
        public int RangoHasta { get; set; }
        public List<RequestRangoConcepto> RangoConcepto { get; set; } = [];
    }
    public class RequestRangoConcepto
    {
        public int IdConcepto { get; set; }
        public decimal PorcentajeDescuento { get; set; }
    }
}
