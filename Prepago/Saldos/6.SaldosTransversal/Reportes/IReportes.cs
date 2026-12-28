using _2.SaldosContratosDatos.ModelosPrepago;
using _6.SaldosTransversal.Entidades;

namespace _6.SaldosTransversal.Reportes
{
    public interface IReportes
    {
        public byte[] GenerarExcelMovimientos(List<Movimientos> movimientos, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento);
        public byte[] GenerarPdfMovimientos(List<Movimientos> movimientos, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento, byte[] logoBytes);
    }
}
