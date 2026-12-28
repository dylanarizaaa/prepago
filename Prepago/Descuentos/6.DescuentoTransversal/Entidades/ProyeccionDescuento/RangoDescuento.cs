namespace _6.DescuentoTransversal.Entidades.ProyeccionDescuento
{
    public class RangoDescuento
    {
        public int IdRango { get; set; }
        public int EnviosRequeridosMinimos { get; set; }
        public int EnviosRequeridosMaximos { get; set; }
        public bool Cumplido { get; set; }
        public List<ConceptoDescuentoDto> Conceptos { get; set; } = [];
    }
}
