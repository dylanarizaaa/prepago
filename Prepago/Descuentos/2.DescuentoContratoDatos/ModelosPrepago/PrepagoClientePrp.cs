using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class PrepagoClientePrp
{
    public long PpcIdPrepagoCliente { get; set; }

    public long PpcIdCliente { get; set; }

    public short PpcIdTipoPrepago { get; set; }

    public short PpcIdEstadoPrepago { get; set; }

    public string PpcIuc { get; set; } = null!;

    public virtual ICollection<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; } = new List<DescuentoInterPayPrp>();

    public virtual ClientePrp PpcIdClienteNavigation { get; set; } = null!;

    public virtual EstadoPrepagoPrp PpcIdEstadoPrepagoNavigation { get; set; } = null!;

    public virtual TipoPrepagoPrp PpcIdTipoPrepagoNavigation { get; set; } = null!;
}
