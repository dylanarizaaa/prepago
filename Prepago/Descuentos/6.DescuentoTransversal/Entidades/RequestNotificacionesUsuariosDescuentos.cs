using System.ComponentModel.DataAnnotations;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestNotificacionesUsuariosDescuentos
    {
        [StringLength(150)]
        public string? Correo { get; set; }
        public bool Parametrizador { get; set; }
    }
}
