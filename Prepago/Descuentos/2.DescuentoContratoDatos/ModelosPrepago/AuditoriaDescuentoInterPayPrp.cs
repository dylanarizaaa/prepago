using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class AuditoriaDescuentoInterPayPrp
{
    public int AdipId { get; set; }

    public int AdipIdDescuento { get; set; }

    public long AdipIdPrepagoCliente { get; set; }

    public int? AdipIdRango { get; set; }

    public int? AdipCantidadGuia { get; set; }

    public decimal? AdipMonto { get; set; }

    public DateTime AdipFecha { get; set; }

    public string AdipUsuarioCreacion { get; set; } = null!;

    public string AdipActa { get; set; } = null!;

    public short? AdipIdTipoDescuento { get; set; }

    public DateTime? AdipFechaVigencia { get; set; }

    public string AdipModificadoPor { get; set; } = null!;

    public DateTime AdipFechaModificacion { get; set; }
}
