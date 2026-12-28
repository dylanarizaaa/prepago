using _6.DescuentoTransversal.Generico;

namespace _6.DescuentoTransversal.Entidades
{
    public class ResponseConsultaDescuentosPaginado 
    {
        public ResultadoPaginado<ResponseDescuento> ListadoDescuentos { get; set; }
        public ResponseCliente? Cliente { get; set; }
    }
}