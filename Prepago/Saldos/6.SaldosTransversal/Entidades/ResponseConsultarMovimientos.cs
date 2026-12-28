using System.ComponentModel;

namespace _6.SaldosTransversal.Entidades
{
    public class ResponseConsultarMovimientos
    {
        public long TotalRegistros { get; set; }
        public long TotalPaginas { get; set; }
        public List<Movimientos>? ListaMovimientos { get; set; }
        public byte[]? ArchivoBytes { get; set; }
        public string? NombreArchivo { get; set; }
        public string? ContentType { get; set; }
    }

    public class Movimientos
    {
        public long IdMovimiento { get; set; }
        public long IdPrePagoCliente { get; set; }
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? Nombre { get; set; }
        public string? IUC { get; set; }
        public short IdTipoMovimiento { get; set; }
        public string? TipoMovimiento { get; set; }
        public string? TipoMovimientoDescripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string? DescripcionCorta { get; set; }
        public string? Descripcion { get; set; }
        public decimal Valor { get; set; }
        public string? Banco { get; set; }
        public string? TipoCuenta { get; set; }
        public string? NumeroCuenta { get; set; }
        public string? NumeroAprobacion { get; set; }
        public string? ClienteTransferencia { get; set; }
        public string? DocumentoClienteTransferecia { get; set; }
        public string? MotivoRechazo { get; set; }
        public List<DetallePago>? DetallePago { get; set; }
        public short? IdEstadoMovimiento { get; set; }
        public string? EstadoMOvimiento { get; set; }
        public string? IdTransaccion { get; set; }
    }

    public class DetallePago
    {
        [Description("Descripción (Guia,Empaque)")]
        public string? T { get; set; }
        [Description("Valor")]
        public string? V { get; set; }
    }
}
