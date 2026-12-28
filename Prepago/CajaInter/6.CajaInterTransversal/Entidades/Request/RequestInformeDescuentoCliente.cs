using System.ComponentModel.DataAnnotations;
using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Entidades.Request;

public class RequestInformeDescuentoCliente
{
    [Required]
    public EnumTipoDescuento TipoDescuento { get; set; }

    [Required]
    public DateTime FechaInicio { get; set; }

    [Required]
    public DateTime FechaFinal { get; set; }

    [StringLength(50)]
    public string? Cedula { get; set; }

    public int NumeroPagina { get; set; }

    public int TamanoPagina { get; set; } = 10;
}
