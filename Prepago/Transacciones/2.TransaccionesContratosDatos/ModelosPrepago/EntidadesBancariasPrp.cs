using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class EntidadesBancariasPrp
{
    public string EntCodigoEntidad { get; set; } = null!;

    public string EntNombreEntidad { get; set; } = null!;

    public DateTime EntFechaCreacion { get; set; }

    public string EntUsuarioCreacion { get; set; } = null!;

    public sbyte EntEstado { get; set; }

    public virtual ICollection<BeneficiarioPrp> BeneficiarioPrps { get; set; } = new List<BeneficiarioPrp>();

    public virtual ICollection<LogBeneficiarioPrp> LogBeneficiarioPrps { get; set; } = new List<LogBeneficiarioPrp>();
}
