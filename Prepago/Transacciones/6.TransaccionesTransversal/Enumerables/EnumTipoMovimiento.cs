using System.ComponentModel;

namespace _6.TransaccionesTransversal.Enumerables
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
        [Description("Devolución Guía Anulada")]
        DevolucionGuiaAnulada = 8,
        [Description("Recarga Nequi")]
        RecargaNequi = 9,
        [Description("Recarga Payzen Tarjeta debitó/crédito")]
        RecargaPayzenTD_TC = 10,
        [Description("Recarga Payzen PSE")]    
        RecargaPayzenPSE = 11, 
        [Description("Transferencia Inter Pay")]
        TransferenciaInterPay = 12,
        [Description("Depósito Transferencia Inter Pay")]
        DepósitoTransferenciaInterPay = 13,
        [Description("Ajuste egreso transacción duplicada")]
        AjusteEgresoTransaccionDuplicada = 14,
        [Description("Descuento por cambio de estado")]
        DescuentoPorCambioEstado = 15
    }
}
