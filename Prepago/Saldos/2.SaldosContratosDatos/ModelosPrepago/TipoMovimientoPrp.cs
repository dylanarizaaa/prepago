using System;
using System.Collections.Generic;

namespace _2.SaldosContratosDatos.ModelosPrepago;

public partial class TipoMovimientoPrp
{
    public short TmppIdTipoMovimiento { get; set; }

    public string TmppNombre { get; set; } = null!;

    public string TmppDescripcion { get; set; } = null!;

    public string TmppGrupo { get; set; } = null!;

    public sbyte TmppActivo { get; set; }

    public short TmppIdTipoMovimientoContable { get; set; }

    public DateTime TmppFechaCreacion { get; set; }

    public string TmppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<MovimientoPrp> MovimientoPrps { get; set; } = new List<MovimientoPrp>();

    public virtual TipoMovimientoContablePrp TmppIdTipoMovimientoContableNavigation { get; set; } = null!;
}
