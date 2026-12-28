using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class VistaSaldoPorUsuario
{
    public short PpcIdTipoPrepago { get; set; }

    public long PpcIdPrepagoCliente { get; set; }

    public long CppIdCliente { get; set; }

    public string CppIdTipoDocumento { get; set; } = null!;

    public string CppNumeroDocumento { get; set; } = null!;

    public decimal ValorEnCaja { get; set; }

    public decimal ValorRecargaCanje { get; set; }
}
