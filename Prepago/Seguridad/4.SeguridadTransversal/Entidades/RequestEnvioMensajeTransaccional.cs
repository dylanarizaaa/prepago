using _4.SeguridadTransversal.Entidades.Enumerables;
using System.ComponentModel.DataAnnotations;

namespace _4.SeguridadTransversal.Entidades
{
    public class RequestEnvioMensajeTransaccional
    {
        [Required]
        public EnumTipoDocumento TipoDocumento { get; set; }
        [Required]
        public string? NumeroDocumento { get; set; }
        [Required]
        public EnumTipoPrepago TipoPrepago { get; set; }
        [Required]
        public EnumCanalEnvioMensajeTransaccional TipoEnvio { get; set; }
    }
}
