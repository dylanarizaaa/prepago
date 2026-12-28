using _6.TransaccionesTransversal.Enumerables;
using System.ComponentModel.DataAnnotations;
using static _6.TransaccionesTransversal.Entidades.ValidacionesPersonalizadas;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestClientePrepago
    {
        [Required]
        [StringLength(100)]
        public string? PrimerNombre { get; set; }

        [StringLength(100)]
        public string? SegundoNombre { get; set; }

        [RequiredIfTipoDocumentoAttribute(EnumTipoDocumento.CC
            , ErrorMessage = "El campo PrimerApellido es requerido cuando el tipo de documento es CC")]
        [StringLength(100)]
        public string? PrimerApellido { get; set; }

        [StringLength(100)]
        public string? SegundoApellido { get; set; }

        [RequiredIf(nameof(TipoDocumento), 0)]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        [StringLength(50)]
        public string? NumeroDocumento { get; set; }

        [StringLength(20)]
        public string? Celular { get; set; }

        [StringLength(150)]
        public string? Correo { get; set; }

        [RequiredIf(nameof(TipoPrepago), 0)]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [Required]
        [StringLength(100)]
        public string? Usuario { get; set; }

        [Required]
        public short IdAplicacion { get; set; }
    }
}
