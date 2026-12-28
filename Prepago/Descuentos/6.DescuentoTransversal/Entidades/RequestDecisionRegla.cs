using System.ComponentModel.DataAnnotations;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestDecisionRegla
    {
        public int IdPeriodo { get; set; }
        public bool Estado { get; set; }
        [StringLength(500)]
        public string? Comentario { get; set; }
        public bool ConfirmarAnulacion { get; set; }
    }
}
