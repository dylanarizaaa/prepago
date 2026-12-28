using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class CodigoTransaccionalPrepagoPrp
{
    public long CtpIdCodigo { get; set; }

    public long CtpIdPrePagoCliente { get; set; }

    public string CtpCodigoConfirmacionTransaccional { get; set; } = null!;

    public bool CtpCodigoConfirmacionValidado { get; set; }

    public DateTime CtpFechaGeneracionCodigoTransaccional { get; set; }

    public bool CtpEnviosCodigosTransaccionalesBloqueado { get; set; }

    public short CtpIntentosFallidosCodigoTransaccional { get; set; }

    public short CtpCantidadCodigosTransaccionalesEnviados { get; set; }

    public string CtpUsuarioCreacion { get; set; } = null!;

    public int CtpIdAplicacion { get; set; }

    public virtual PrepagoClientePrp CtpIdPrePagoClienteNavigation { get; set; } = null!;
}
