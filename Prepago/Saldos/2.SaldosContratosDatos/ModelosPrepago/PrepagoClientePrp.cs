using System;
using System.Collections.Generic;

namespace _2.SaldosContratosDatos.ModelosPrepago;

public partial class PrepagoClientePrp
{
    public long PpcIdPrepagoCliente { get; set; }

    public long PpcIdCliente { get; set; }

    public short PpcIdTipoPrepago { get; set; }

    public short PpcIdEstadoPrepago { get; set; }

    public string PpcIuc { get; set; } = null!;

    public virtual ICollection<CodigoTransaccionalPrepagoPrp> CodigoTransaccionalPrepagoPrps { get; set; } = new List<CodigoTransaccionalPrepagoPrp>();

    public virtual ICollection<LogPrepagoClientePrp> LogPrepagoClientePrps { get; set; } = new List<LogPrepagoClientePrp>();

    public virtual ICollection<MovimientoPrp> MovimientoPrps { get; set; } = new List<MovimientoPrp>();

    public virtual ClientePrp PpcIdClienteNavigation { get; set; } = null!;

    public virtual EstadoPrepagoPrp PpcIdEstadoPrepagoNavigation { get; set; } = null!;

    public virtual TipoPrepagoPrp PpcIdTipoPrepagoNavigation { get; set; } = null!;

    public virtual ICollection<RecargaCodigoQrPrp> RecargaCodigoQrPrps { get; set; } = new List<RecargaCodigoQrPrp>();

    public virtual SaldoClientePrp? SaldoClientePrp { get; set; }

    public virtual ICollection<SolicitudTransferenciaPrp> SolicitudTransferenciaPrps { get; set; } = new List<SolicitudTransferenciaPrp>();
}
