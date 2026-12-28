namespace _6.DescuentoTransversal.Entidades.ProyeccionDescuento
{
    public class ConceptoDescuentoDto
    {
        public int IdConcepto { get; set; }
        public string NombreConcepto { get; set; } = string.Empty;
        public decimal PorcentajeDescuento { get; set; }
    }
}
