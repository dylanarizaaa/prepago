using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class TipoMovimientoContablePrp
{
    public short TmcppIdTipoMovimientoContable { get; set; }

    public string TmcppNombre { get; set; } = null!;

    public DateTime TmcppFechaCreacion { get; set; }

    public string TmcppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<TipoMovimientoPrp> TipoMovimientoPrpTmppIdTipoMovimientoCajaInterPayNavigations { get; set; } = new List<TipoMovimientoPrp>();

    public virtual ICollection<TipoMovimientoPrp> TipoMovimientoPrpTmppIdTipoMovimientoContableNavigations { get; set; } = new List<TipoMovimientoPrp>();
}
