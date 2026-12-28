using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class ClientePrp
{
    public long CppIdCliente { get; set; }

    public string CppPrimerNombre { get; set; } = null!;

    public string? CppSegundoNombre { get; set; }

    public string CppPrimerApellido { get; set; } = null!;

    public string? CppSegundoApellido { get; set; }

    public string CppIdTipoDocumento { get; set; } = null!;

    public string CppNumeroDocumento { get; set; } = null!;

    public string? CppNumeroCelular { get; set; }

    public string? CppCorreoElectronico { get; set; }

    public DateTime CppFechaCreacion { get; set; }

    public string CppUsuarioCreacion { get; set; } = null!;

    public string? CppUsuarioModificacion { get; set; }

    public DateTime? CppFechaModificacion { get; set; }

    public virtual TipoDocumentoPrp CppIdTipoDocumentoNavigation { get; set; } = null!;

    public virtual ICollection<PrepagoClientePrp> PrepagoClientePrps { get; set; } = new List<PrepagoClientePrp>();

    public virtual ICollection<SaldoClientePrp> SaldoClientePrps { get; set; } = new List<SaldoClientePrp>();
}
