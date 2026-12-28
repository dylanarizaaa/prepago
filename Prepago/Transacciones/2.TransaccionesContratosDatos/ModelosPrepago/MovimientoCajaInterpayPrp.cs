using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class MovimientoCajaInterpayPrp
{
    public long MciIdMovimientoCaja { get; set; }

    public long MciIdPrepagoCliente { get; set; }

    public short MciIdTipoMovimiento { get; set; }

    public DateTime MciFecha { get; set; }

    public decimal MciValorIngreso { get; set; }

    public decimal MciValorEgreso { get; set; }

    public long MciIdMovimiento { get; set; }

    public string MciUsuarioCreacion { get; set; } = null!;

    public virtual MovimientoPrp MciIdMovimientoNavigation { get; set; } = null!;

    public virtual PrepagoClientePrp MciIdPrepagoClienteNavigation { get; set; } = null!;

    public virtual TipoMovimientoPrp MciIdTipoMovimientoNavigation { get; set; } = null!;
}
