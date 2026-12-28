using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class EstadoMovimientoPrp
{
    public short EmpIdEstadoMovimientoPrp { get; set; }

    public string EmpNombreEstadoMovimientoPrp { get; set; } = null!;

    public bool EmpActivoPrp { get; set; }

    public DateTime EmpFechaCreacionPrp { get; set; }

    public string EmpUsurioCreacionPrp { get; set; } = null!;

    public virtual ICollection<RecargaInterPayPrp> RecargaInterPayPrps { get; set; } = new List<RecargaInterPayPrp>();

    public virtual ICollection<SolicitudTransferenciaPrp> SolicitudTransferenciaPrps { get; set; } = new List<SolicitudTransferenciaPrp>();
}
