using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class TipoPrepagoPrp
{
    public short TppIdTipoPrepago { get; set; }

    public string TppNombre { get; set; } = null!;

    public sbyte TppActivo { get; set; }

    public DateTime TppFechaCreacion { get; set; }

    public string TppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<PrepagoClientePrp> PrepagoClientePrps { get; set; } = new List<PrepagoClientePrp>();
}
