using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class TipoDocumentoPrp
{
    public string TdppIdTipoDocumento { get; set; } = null!;

    public string TdppDescripcion { get; set; } = null!;

    public sbyte TdppActivo { get; set; }

    public DateTime TdppFechaCreacion { get; set; }

    public string TdppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<BeneficiarioPrp> BeneficiarioPrps { get; set; } = new List<BeneficiarioPrp>();

    public virtual ICollection<ClientePrp> ClientePrps { get; set; } = new List<ClientePrp>();

    public virtual ICollection<LogBeneficiarioPrp> LogBeneficiarioPrps { get; set; } = new List<LogBeneficiarioPrp>();
}
