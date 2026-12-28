using System.ComponentModel.DataAnnotations;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestDescuento
    {
        public long IdCliente { get; set; }
        [StringLength(100)]
        public string Acta { get; set; } = null!;
        public DateTime FechaVigencia { get; set; }
        public List<ConceptoDescuento> ConceptoDescuento { get; set; } = [];

    }

}