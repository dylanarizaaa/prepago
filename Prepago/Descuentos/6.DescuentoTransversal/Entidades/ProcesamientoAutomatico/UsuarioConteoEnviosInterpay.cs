using System.ComponentModel.DataAnnotations;


namespace _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico
{
    public class UsuarioConteoEnviosInterpay
    {
        [Required(ErrorMessage = "El id cliente es obligatorio.")]
        public long IdPrepagoCliente { get; set; }

        [Required(ErrorMessage = "El tipo de identificación es obligatorio.")]
        public string IdTipoIdentificacion { get; set; } = null!;

        [Required(ErrorMessage = "El número de identificación es obligatorio.")]
        public string NumeroIdentificacion { get; set; } = null!;

        public long IdTipoPrepago { get; set; }

        public int CantidadGuias { get; set; } = 0;
        public decimal Monto { get; set; } = 0;
        public int DiasActivo { get; set; } = 0;
    }
}
