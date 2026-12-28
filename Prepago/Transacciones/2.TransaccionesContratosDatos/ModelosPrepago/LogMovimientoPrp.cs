using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class LogMovimientoPrp
{
    public long LmppIdLogMovimiento { get; set; }

    public long? LmppIdMovimiento { get; set; }

    public short? LmppIdEstadoMovimiento { get; set; }

    public string? LmppUsuario { get; set; }

    public DateTime? LmppFecha { get; set; }

    public int? LmppAplicacion { get; set; }

    public virtual EstadoMovimientoPrp? LmppIdEstadoMovimientoNavigation { get; set; }

    public virtual MovimientoPrp? LmppIdMovimientoNavigation { get; set; }
}
