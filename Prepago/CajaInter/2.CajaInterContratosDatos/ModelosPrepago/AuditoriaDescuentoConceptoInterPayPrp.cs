using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class AuditoriaDescuentoConceptoInterPayPrp
{
    public int AdciIdDescuentoConceptoAuditoria { get; set; }

    public int AdciIdDescuentoConcepto { get; set; }

    public int AdciIdDescuento { get; set; }

    public int AdciIdConcepto { get; set; }

    public decimal AdciPorcentajeDescuento { get; set; }

    public DateTime AdciFechaVigencia { get; set; }

    public DateTime AdciFechaCreacion { get; set; }

    public string AdciUsuarioCreacion { get; set; } = null!;

    public string? AdciModificadoPor { get; set; }

    public DateTime? AdciFechaModificacion { get; set; }
}
