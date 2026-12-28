using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class PrepagoClientePrp
{
    public long PpcIdPrepagoCliente { get; set; }

    public long PpcIdCliente { get; set; }

    public short PpcIdTipoPrepago { get; set; }

    public short PpcIdEstadoPrepago { get; set; }

    public string PpcIuc { get; set; } = null!;

    public virtual ICollection<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; } = new List<DescuentoInterPayPrp>();

    public virtual ICollection<MovimientoCajaInterpayPrp> MovimientoCajaInterpayPrps { get; set; } = new List<MovimientoCajaInterpayPrp>();

    public virtual ICollection<MovimientoPrp> MovimientoPrps { get; set; } = new List<MovimientoPrp>();

    public virtual ClientePrp PpcIdClienteNavigation { get; set; } = null!;

    public virtual ICollection<SolicitudTransferenciaPrp> SolicitudTransferenciaPrps { get; set; } = new List<SolicitudTransferenciaPrp>();
}
