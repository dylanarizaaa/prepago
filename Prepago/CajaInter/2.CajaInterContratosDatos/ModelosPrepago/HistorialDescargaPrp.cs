using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class HistorialDescargaPrp
{
    public long HdpIdHistorialDescarga { get; set; }

    public string? HdpTipoArchivo { get; set; }

    public string? HdpNombreArchivo { get; set; }

    public string? HdpUsuarioDescarga { get; set; }

    public DateTime? HdpFechaCreacion { get; set; }
}
