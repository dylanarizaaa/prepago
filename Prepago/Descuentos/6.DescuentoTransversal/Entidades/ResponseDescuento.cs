using _6.DescuentoTransversal.Enumerables;

namespace _6.DescuentoTransversal.Entidades
{
    public class ResponseDescuento 
    {
        public int IdDescuento { get; set; }
        public EnumTipoDescuento TipoDescuento { get; set; }
        public string Acta { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaCambio { get; set; }
        public DateTime? FechaVigencia { get; set; }
        public string NombreUsuarioGraba { get; set; }
    }
}