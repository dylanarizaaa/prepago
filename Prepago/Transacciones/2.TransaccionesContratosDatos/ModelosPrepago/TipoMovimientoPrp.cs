using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class TipoMovimientoPrp
{
    public short TmppIdTipoMovimiento { get; set; }

    public string TmppNombre { get; set; } = null!;

    public string TmppDescripcion { get; set; } = null!;

    public string TmppGrupo { get; set; } = null!;

    public sbyte TmppActivo { get; set; }

    public short TmppIdTipoMovimientoContable { get; set; }

    public short TmppIdTipoMovimientoCajaInterPay { get; set; }

    public DateTime TmppFechaCreacion { get; set; }

    public string TmppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<MovimientoCajaInterpayPrp> MovimientoCajaInterpayPrps { get; set; } = new List<MovimientoCajaInterpayPrp>();

    public virtual ICollection<MovimientoPrp> MovimientoPrps { get; set; } = new List<MovimientoPrp>();

    public virtual ICollection<RecargaInterPayPrp> RecargaInterPayPrps { get; set; } = new List<RecargaInterPayPrp>();

    public virtual TipoMovimientoContablePrp TmppIdTipoMovimientoCajaInterPayNavigation { get; set; } = null!;

    public virtual TipoMovimientoContablePrp TmppIdTipoMovimientoContableNavigation { get; set; } = null!;
}
