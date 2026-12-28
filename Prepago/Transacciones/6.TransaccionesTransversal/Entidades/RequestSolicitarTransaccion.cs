using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _6.TransaccionesTransversal.Enumerables;
using static _6.TransaccionesTransversal.Entidades.ValidacionesPersonalizadas;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestSolicitarTransaccion
    {
        [RequiredIf(nameof(TipoDocumento), 0)]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        [StringLength(50)]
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

        [StringLength(50)]
        public string? IdCiudad { get; set; }

        [StringLength(20)]
        public string? IdTipoDocumentoTercero { get; set; }

        [StringLength(50)]
        public string? NumeroDocumentoTercero { get; set; }

        [StringLength(100)]
        public string? PrimerNombreTercero { get; set; }

        [StringLength(100)]
        public string? PrimerApellidoTercero { get; set; }

        [StringLength(200)]
        public string? NombresTercero { get; set; }

        [StringLength(250)]
        public string? DireccionTercero { get; set; }

        [StringLength(50)]
        public string? TelefonoTercero { get; set; }

        [StringLength(150)]
        public string? CorreoTercero { get; set; }

        [StringLength(50)]
        public string? NumeroCuentaTercero { get; set; }

        [StringLength(50)]
        public string? TipoCuentaTercero { get; set; }

        [StringLength(100)]
        public string? NombreTipoCuentaTercero { get; set; }

        [StringLength(50)]
        public string? IdBancoTercero { get; set; }

        [StringLength(150)]
        public string? NombreBancoTercero { get; set; }

        [Required]
        [StringLength(100)]
        public string? Usuario { get; set; }

        [Required]
        public int IdAplicacion { get; set; }

        public ulong ReportadoCaja { get; set; }

        [Required]
        [StringLength(20)]
        public string CodigoOtp { get; set; }
        public long IdCuentabancaria { get; set; }
    }
}
