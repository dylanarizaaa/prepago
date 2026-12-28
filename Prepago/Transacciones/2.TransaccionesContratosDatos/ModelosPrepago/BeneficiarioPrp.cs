using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class BeneficiarioPrp
{
    public long BppIdBeneficiario { get; set; }

    public long PpcIdPrepagoCliente { get; set; }

    public string TdppIdTipoDocumento { get; set; } = null!;

    public string BppPrimerNombre { get; set; } = null!;

    public string? BppSegundoNombre { get; set; }

    public string BppPrimerApellido { get; set; } = null!;

    public string? BppSegundoApellido { get; set; }

    public string BppNumeroDocumento { get; set; } = null!;

    public string BppNumeroCuentaBancaria { get; set; } = null!;

    public string BppCodigoEntidad { get; set; } = null!;

    public sbyte IdTipoCuentaBancaria { get; set; }

    public string BppUsuarioCreacion { get; set; } = null!;

    public DateTime BppFechaCreacion { get; set; }

    public string? BppUsuarioModificacion { get; set; }

    public DateTime? BppFechaModificacion { get; set; }

    public sbyte BppEstado { get; set; }

    public DateTime? BppFechaUltimaTransferencia { get; set; }

    public virtual EntidadesBancariasPrp BppCodigoEntidadNavigation { get; set; } = null!;

    public virtual TipoCuentaPec IdTipoCuentaBancariaNavigation { get; set; } = null!;

    public virtual ICollection<LogBeneficiarioPrp> LogBeneficiarioPrps { get; set; } = new List<LogBeneficiarioPrp>();

    public virtual PrepagoClientePrp PpcIdPrepagoClienteNavigation { get; set; } = null!;

    public virtual TipoDocumentoPrp TdppIdTipoDocumentoNavigation { get; set; } = null!;
}
