using _6.DescuentoTransversal.Enumerables;
using System.ComponentModel.DataAnnotations;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestDatosUsuario
    {
        [Required]
        public EnumTipoDocumento TipoDocumento { get; set; }
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]+$",
            ErrorMessage = "El número de documento no puede contener caracteres especiales.")]
        public string NumeroDocumento { get; set; }
        public EnumTipoPrepago TipoPrepago { get; set; } = (EnumTipoPrepago)1;
    }
}
