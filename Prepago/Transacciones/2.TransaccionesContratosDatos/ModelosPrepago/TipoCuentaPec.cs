using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class TipoCuentaPec
{
    public sbyte TcbIdTipoCuenta { get; set; }

    public string TcbNombreTipoCuenta { get; set; } = null!;

    public sbyte TcbActivo { get; set; }

    public DateTime TcbFechaCreacion { get; set; }

    public string TcbUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<BeneficiarioPrp> BeneficiarioPrps { get; set; } = new List<BeneficiarioPrp>();

    public virtual ICollection<LogBeneficiarioPrp> LogBeneficiarioPrps { get; set; } = new List<LogBeneficiarioPrp>();
}
