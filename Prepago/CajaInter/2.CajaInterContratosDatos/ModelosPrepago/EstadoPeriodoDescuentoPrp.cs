using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class EstadoPeriodoDescuentoPrp
{
    public int ErdIdEstado { get; set; }

    public string ErdNombre { get; set; } = null!;

    public string ErdUsuarioCreacion { get; set; } = null!;

    public DateTime ErdFechaCreacion { get; set; }

    public virtual ICollection<PeriodoEnviosDescuentoPrp> PeriodoEnviosDescuentoPrps { get; set; } = new List<PeriodoEnviosDescuentoPrp>();
}
