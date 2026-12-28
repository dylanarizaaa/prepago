using System.ComponentModel.DataAnnotations;
using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Entidades.Request;

public class RequestObtenerInformeDescuento
{
    [Required]
    public DateTime FechaInicio { get; set; }

    [Required]
    public DateTime FechaFinal { get; set; }

    [Required]
    public EnumTipoInformeDescuento TipoInforme { get; set; }
    public List<string>? Guias { get; set; }

    [StringLength(50)]
    public string? Cedula { get; set; }

    public DateTime? FechaInicioUsuario { get; set; }

    public DateTime? FechaFinalUsuario { get; set; }
    public EnumTipoDescuento? TipoDescuento { get; set; }


}
