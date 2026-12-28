using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class PrepagoDescuentoAuditorium
{
    public long Id { get; set; }

    public int? IdDescuento { get; set; }

    public string? CampoModificado { get; set; }

    public decimal? ValorAnterior { get; set; }

    public decimal? ValorNuevo { get; set; }

    public string? ModificadoPor { get; set; }

    public DateTime? FechaModificacion { get; set; }
}
