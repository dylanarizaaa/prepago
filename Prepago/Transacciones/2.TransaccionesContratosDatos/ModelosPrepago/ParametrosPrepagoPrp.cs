using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class ParametrosPrepagoPrp
{
    public string PprIdParametro { get; set; } = null!;

    public string PprValorParametro { get; set; } = null!;

    public string? PprDescripcion { get; set; }

    public DateTime? PprFecha { get; set; }

    public string? PprUsuarioCreacion { get; set; }
}
