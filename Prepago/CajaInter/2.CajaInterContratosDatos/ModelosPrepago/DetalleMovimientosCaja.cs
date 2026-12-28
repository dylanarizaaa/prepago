using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class DetalleMovimientosCaja
{
    public long IdMovimiento { get; set; }

    public long? IdMovimientoReverso { get; set; }

    public short IdTipoMovimiento { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public DateTime FechaMovimiento { get; set; }

    public string Usuario { get; set; } = null!;

    public decimal Valor { get; set; }

    public string Naturaleza { get; set; } = null!;

    public string IdentificacionCliente { get; set; } = null!;

    public string TipoIdentificacionCliente { get; set; } = null!;

    public string? NombreCliente { get; set; }

    public string? DetallePago { get; set; }

    public string? IdAprobacion { get; set; }

    public string? IdTransaccion { get; set; }

    public short? IdEstadoRecarga { get; set; }

    public string? EmpNombreEstadoMovimientoPrp { get; set; }
}
