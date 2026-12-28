using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class FormaDescuentoPrp
{
    public int TadIdForma { get; set; }

    public string TadNombre { get; set; } = null!;

    public string? TadUsuarioCreacion { get; set; }

    public DateTime? TadFechaCreacion { get; set; }

    public virtual ICollection<PeriodoEnviosDescuentoPrp> PeriodoEnviosDescuentoPrps { get; set; } = new List<PeriodoEnviosDescuentoPrp>();
}
