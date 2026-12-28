using System.ComponentModel.DataAnnotations;

namespace _6.CajaInterTransversal.Entidades.Request;

public class RequestEnviarInformeDescuentoCliente
{
    [Required]
    public DateTime FechaInicio { get; set; }

    [Required]
    public DateTime FechaFinal { get; set; }

    public string? Cedula { get; set; }

}
