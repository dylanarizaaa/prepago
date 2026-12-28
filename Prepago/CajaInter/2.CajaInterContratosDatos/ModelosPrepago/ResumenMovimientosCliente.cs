using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class ResumenMovimientosCliente
{
    [Display(Name = "Cédula")]
    public string NumeroDocumento { get; set; } = null!;

    [Display(Name = "Nombre")]
    public string? NombreCompleto { get; set; }

    [Display(Name = "Año")]
    public int? Anio { get; set; }

    [Display(Name = "Ingreso")]
    public decimal? TotalIngresos { get; set; }

    [Display(Name = "Egreso")]
    public decimal? TotalEgresos { get; set; }

    [Display(Name = "Saldo usuario")]
    public decimal? TotalGeneral { get; set; }
}
