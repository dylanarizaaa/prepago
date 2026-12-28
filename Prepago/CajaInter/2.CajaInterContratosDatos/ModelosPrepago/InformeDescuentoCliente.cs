namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class InformeDescuentoCliente
{
    public string Origen { get; set; } = null!;
    public int IdPeriodo { get; set; }

    public int IdRegistro { get; set; }

    public int IdDescuento { get; set; }

    public long IdPrepagoCliente { get; set; }

    public string NumeroIdentificacion { get; set; } = null!;

    public string NombreCliente { get; set; } = null!;

    public decimal DescuentoPagoEnCasa { get; set; }

    public decimal DescuentoFlete { get; set; }

    public string TipoDescuento { get; set; } = null!;

    public string RangoDescuento { get; set; } = null!;

    public DateTime FechaInicialDescuento { get; set; }

    public DateTime FechaFinalDescuento { get; set; }

    public int NumeroMovilizados { get; set; }

    public int CantidadGuias { get; set; }

    public string Estado { get; set; } = null!;
}
