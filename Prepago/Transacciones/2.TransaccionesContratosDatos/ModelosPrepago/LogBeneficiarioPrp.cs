using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class LogBeneficiarioPrp
{
    public long LbpIdLogBeneficiario { get; set; }

    public long BppIdBeneficiario { get; set; }

    public long PpcIdPrepagoCliente { get; set; }

    public string TdppIdTipoDocumento { get; set; } = null!;

    public string LbpPrimerNombre { get; set; } = null!;

    public string? LbpSegundoNombre { get; set; }

    public string LbpPrimerApellido { get; set; } = null!;

    public string? LbpSegundoApellido { get; set; }

    public string LbpNumeroDocumento { get; set; } = null!;

    public string LbpNumeroCuentaBancaria { get; set; } = null!;

    public string BppCodigoEntidad { get; set; } = null!;

    public sbyte TbcIdTipoCuentaBancaria { get; set; }

    public string LbpUsuarioCreacion { get; set; } = null!;

    public DateTime LbpFechaCreacion { get; set; }

    public string? LbpUsuarioModificacion { get; set; }

    public DateTime? LbpFechaModificacion { get; set; }

    public DateTime? LbpFechaUltimaTransferencia { get; set; }

    public DateTime LbpFechaLog { get; set; }

    public virtual EntidadesBancariasPrp BppCodigoEntidadNavigation { get; set; } = null!;

    public virtual BeneficiarioPrp BppIdBeneficiarioNavigation { get; set; } = null!;

    public virtual PrepagoClientePrp PpcIdPrepagoClienteNavigation { get; set; } = null!;

    public virtual TipoCuentaPec TbcIdTipoCuentaBancariaNavigation { get; set; } = null!; 

    public virtual TipoDocumentoPrp TdppIdTipoDocumentoNavigation { get; set; } = null!;
}
