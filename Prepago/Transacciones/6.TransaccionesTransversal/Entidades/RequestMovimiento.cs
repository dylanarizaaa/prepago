using System.ComponentModel.DataAnnotations;
using _6.TransaccionesTransversal.Enumerables;
using static _6.TransaccionesTransversal.Entidades.ValidacionesPersonalizadas;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestMovimiento
    {
        [RequiredIf(nameof(TipoDocumento), 0)]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        public string? NumeroDocumento { get; set; }

        [RequiredIf(nameof(TipoPrepago), 0)]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [RequiredIf(nameof(TipoMovimiento), 0)]
        public EnumTipoMovimiento TipoMovimiento { get; set; }

        [StringLength(255)]
        public string? DescripcionCorta { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        public decimal Valor { get; set; }

        [StringLength(100)]
        public string? Banco { get; set; }

        [StringLength(50)]
        public string? TipoCuenta { get; set; }

        [StringLength(50)]
        public string? NumeroCuenta { get; set; }

        public List<DetallePago>? DetallePago { get; set; }

        [StringLength(50)]
        public string? NumeroAprobacion { get; set; }

        [StringLength(150)]
        public string? ClienteTransferencia { get; set; }

        [StringLength(50)]
        public string? DocumentoClienteTransferecia { get; set; }

        [StringLength(255)]
        public string? MotivoRechazo { get; set; }

        [StringLength(100)]
        public string? FranquiciaAprobacion { get; set; }

        [Required]
        [StringLength(100)]
        public string? Usuario { get; set; }

        [Required]
        public int IdAplicacion { get; set; }
        public long? IdMovimientoReverso { get; set; }
        public ulong? ReportadoAcajaBanco { get; set; }
    }
}
