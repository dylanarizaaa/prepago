using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class LogMediosDePagoPrp
{
    public long LmpIdLogMedioDePago { get; set; }

    public long? LmpIdPrepagoCliente { get; set; }

    public long? LmpIdMovimiento { get; set; }

    public short LmpStatusCode { get; set; }

    public string LmpRequest { get; set; } = null!;

    public string LmpResponse { get; set; } = null!;

    public DateTime LmpFechaTransaccion { get; set; }

    public string LmpTipoPeticion { get; set; } = null!;

    public virtual MovimientoPrp? LmpIdMovimientoNavigation { get; set; }

    public virtual PrepagoClientePrp? LmpIdPrepagoClienteNavigation { get; set; }
}
