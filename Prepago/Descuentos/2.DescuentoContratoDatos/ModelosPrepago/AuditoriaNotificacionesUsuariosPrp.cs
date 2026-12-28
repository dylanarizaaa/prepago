using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class AuditoriaNotificacionesUsuariosPrp
{
    public ulong AnuIdAuditoria { get; set; }

    public ushort AnuIdAccion { get; set; }

    public string? AnuTexto { get; set; }

    public string? AnuModificadoPor { get; set; }

    public DateTime? AnuFechaModificacion { get; set; }

    public virtual AccionesAuditoriaPrp AnuIdAccionNavigation { get; set; } = null!;
}
