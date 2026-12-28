using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class AccionesAuditoriaPrp
{
    public ushort AaIdAccion { get; set; }

    public string AaNombre { get; set; } = null!;

    public string? AaCreadoPor { get; set; }

    public DateTime AaFechaCreacion { get; set; }

    public virtual ICollection<AuditoriaNotificacionesUsuariosPrp> AuditoriaNotificacionesUsuariosPrps { get; set; } = new List<AuditoriaNotificacionesUsuariosPrp>();
}
