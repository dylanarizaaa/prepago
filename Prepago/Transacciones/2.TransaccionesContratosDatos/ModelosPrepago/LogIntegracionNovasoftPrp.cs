using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class LogIntegracionNovasoftPrp
{
    public long LnpIdLogIntegracionNovasoft { get; set; }

    public long? LnpIdSolicitudTransferencia { get; set; }

    public short LnpStatusCode { get; set; }

    public string LnpRequest { get; set; } = null!;

    public string LnpResponse { get; set; } = null!;

    public DateTime LnpFechaTransaccion { get; set; }

    public string LnpTipoPeticion { get; set; } = null!;

    public virtual SolicitudTransferenciaPrp? LnpIdSolicitudTransferenciaNavigation { get; set; }
}
