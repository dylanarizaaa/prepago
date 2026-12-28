using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class SaldoClientePrp
{
    public long ScIdPrepagoCliente { get; set; }

    public long ScIdCliente { get; set; }

    public short ScIdTipoPrepago { get; set; }

    public decimal ScSaldo { get; set; }

    public DateTime? ScFechaUltimaActualizacion { get; set; }

    public virtual ClientePrp ScIdClienteNavigation { get; set; } = null!;

    public virtual PrepagoClientePrp ScIdPrepagoClienteNavigation { get; set; } = null!;
}
