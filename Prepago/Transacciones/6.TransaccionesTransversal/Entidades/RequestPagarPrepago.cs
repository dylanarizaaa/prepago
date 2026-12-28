using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using _6.TransaccionesTransversal.Enumerables;
using static _6.TransaccionesTransversal.Entidades.ValidacionesPersonalizadas;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestPagarPrepago
    {
        [RequiredIf(nameof(TipoDocumento), 0)]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        public string? NumeroDocumento { get; set; }

        [RequiredIf(nameof(TipoPrepago), 0)]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [RequiredIf(nameof(TipoMovimiento), 0)]
        public EnumTipoMovimiento TipoMovimiento { get; set; }

        [Required]
        public decimal Valor { get; set; }

        [StringLength(100)]
        public string? NumeroAprobacion { get; set; }
        public int CodigoOTP { get; set; }
        public EnumCanalEnvioMensajeTransaccional TipoEnvio { get; set; }
        public List<DetallePago>? DetallePago { get; set; }
    }

    public class DetallePago
    {
        [Description("Descripción (Guia,Empaque)")]
        public string? T { get; set; }
        [Description("Valor")]
        public string? V { get; set; }
    }
}
