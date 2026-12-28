using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class EstadoPrepagoPrp
{
    public short EppIdEstadoPrepago { get; set; }

    public string EppNombre { get; set; } = null!;

    public sbyte EppActivo { get; set; }

    public DateTime EppFechaCreacion { get; set; }

    public string EppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<PrepagoClientePrp> PrepagoClientePrps { get; set; } = new List<PrepagoClientePrp>();
}
