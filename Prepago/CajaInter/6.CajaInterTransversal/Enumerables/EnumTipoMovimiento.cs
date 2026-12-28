using System.ComponentModel;

namespace _6.CajaInterTransversal.Enumerables
{
    public enum EnumTipoMovimiento : short
    {           
        [Description("Recarga QR")]
        RecargaQR = 1,
        [Description("Recarga PayZen")]
        RecargaPayZen = 2,
        [Description("Pago Guía POS")]
        PagoGuiaPOS = 3,
        [Description("Pago Guía APP")]
        PagoGuiaAPP = 4,
        [Description("Devolución Pago en Casa")]
        DevolucionPagoCasa = 5,
        [Description("Transferencia de Cuenta")]
        TransferenciaCuentaBancaria = 6,
        [Description("Reverso Transferencia de Cuenta")]
        RerversoTransferenciaCuentaBancaria = 7,       
        [Description("Devolución guía anulada")]
        DevolucionGuiaAnulada = 8,
        [Description("Recarga Nequi")]
        RecargarNequi = 9,
        [Description("Recarga Payzen Tarjeta debitó/crédito")]
        RecargaPayzenTarjetaCreditoDebido = 10,
        [Description("Recarga Payzen PSE")]
        RecargaPayzenPSE = 11
    }
}
