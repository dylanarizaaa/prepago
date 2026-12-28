using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class DescuentoInterPayPrp
{
    public int DipIdDescuento { get; set; }

    public long DipIdPrepagoCliente { get; set; }

    public int? DipIdRango { get; set; }

    public int? DipCantidadGuia { get; set; }

    public long? DipMonto { get; set; }

    public DateTime DipFecha { get; set; }

    public DateTime? DipFechaVigencia { get; set; }

    public string DipUsuarioCreacion { get; set; } = null!;

    public string DipActa { get; set; } = null!;

    public short? DipIdTipoDescuento { get; set; }

    public virtual ICollection<DescuentoConceptoInterpayPrp> DescuentoConceptoInterpayPrps { get; set; } = new List<DescuentoConceptoInterpayPrp>();

    public virtual PrepagoClientePrp DipIdPrepagoClienteNavigation { get; set; } = null!;

    public virtual RangoEnviosDescuentoPrp? DipIdRangoNavigation { get; set; }

    public virtual TipoDescuentoPrp? DipIdTipoDescuentoNavigation { get; set; }
}
