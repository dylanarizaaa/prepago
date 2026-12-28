using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class CargaArchivosPrp
{
    public long CapId { get; set; }

    public string CapHasArchivo { get; set; } = null!;

    public string CapTipoArchivo { get; set; } = null!;

    public string CapDescripcion { get; set; } = null!;

    public ulong CapEstadoCarga { get; set; }

    public string CapUsuarioCreacion { get; set; } = null!;

    public DateTime? CapFechaCreacion { get; set; }
}
