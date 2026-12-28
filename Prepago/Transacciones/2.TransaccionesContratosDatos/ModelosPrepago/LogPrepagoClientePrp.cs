using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class LogPrepagoClientePrp
{
    public long LppcIdLogPrepagoCliente { get; set; }

    public long LppcIdPrepagoCliente { get; set; }

    public short? LppcIdTipoPrepagoValorOriginal { get; set; }

    public short LppcIdTipoPrepagoValorNuevo { get; set; }

    public short? LppcIdEstadoPrepagoValorOriginal { get; set; }

    public short LppcIdEstadoPrepagoValorNuevo { get; set; }

    public DateTime? LppcFecha { get; set; }

    public string? LppcUsuarioRegistro { get; set; }

    public virtual PrepagoClientePrp LppcIdPrepagoClienteNavigation { get; set; } = null!;
}
