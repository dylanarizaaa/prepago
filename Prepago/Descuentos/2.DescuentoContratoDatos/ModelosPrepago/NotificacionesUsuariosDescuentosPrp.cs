using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class NotificacionesUsuariosDescuentosPrp
{
    public ushort NudIdNotificacionUsuario { get; set; }

    public string NudCorreo { get; set; } = null!;

    public string? NudUsuarioRedCorreo { get; set; }

    public string? NudUsuarioCreacion { get; set; }

    public DateTime NudFechaCreacion { get; set; }

    public DateTime? NudFechaActualizacion { get; set; }

    public string? NudUsuarioActualizacion { get; set; }
}
