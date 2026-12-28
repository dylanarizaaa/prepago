using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class DetalleCliente
{
    public long IdPrePagoCliente { get; set; }

    public short IdTipoPrepago { get; set; }

    public short EstadoPrepago { get; set; }

    public string NumeroBolsillo { get; set; } = null!;

    public string TipoDocumento { get; set; } = null!;

    public string NumeroDocumento { get; set; } = null!;

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public string? NumeroCelular { get; set; }

    public string? CorreoElectronico { get; set; }

    public long? IdCodigo { get; set; }

    public string? CodigoConfirmacionTransaccional { get; set; }

    public bool? CodigoConfirmacionValidado { get; set; }

    public DateTime? FechaGeneracionCodigoTransaccional { get; set; }

    public bool? EnviosCodigosTransaccionalesBloqueado { get; set; }

    public short? IntentosFallidosCodigoTransaccional { get; set; }

    public short? CantidadCodigosTransaccionalesEnviados { get; set; }
}
