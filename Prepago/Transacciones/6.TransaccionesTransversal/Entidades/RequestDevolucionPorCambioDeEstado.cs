using System.ComponentModel.DataAnnotations;
using _6.TransaccionesTransversal.Enumerables;
using static _6.TransaccionesTransversal.Entidades.ValidacionesPersonalizadas;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestDevolucionPorCambioDeEstado
    {
        [RequiredIf(nameof(TipoDocumento), 0)]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        public string NumeroDocumento { get; set; }

        [RequiredIf(nameof(TipoPrepago), 0)]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [Required]
        public string NumeroGuia { get; set; }
    }
}
