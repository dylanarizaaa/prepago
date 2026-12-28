using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _6.TransaccionesTransversal.Enumerables;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestBeneficiario : RequestUsuarioInterPay
    {
        [StringLength(20)]
        public string CodigoOtp { get; set; } = null!;

        public EnumTipoDocumento IdTipoDocumentoBeneficiario { get; set; }

        [StringLength(50)]
        public string NumeroDocumentoBeneficiario { get; set; } = null!;

        [StringLength(100)]
        public string PrimerNombre { get; set; } = null!;

        [StringLength(100)]
        public string? SegundoNombre { get; set; }

        [StringLength(100)]
        public string PrimerApellido { get; set; } = null!;

        [StringLength(100)]
        public string? SegundoApellido { get; set; }

        [StringLength(50)]
        public string NumeroCuentaBancaria { get; set; } = null!;

        [StringLength(50)]
        public string CodigoEntidad { get; set; } = null!;

        public EnumTipoCuentaBancaria IdTipoCuentaBancaria { get; set; }
        public sbyte Estado { get; set; }
        public long? IdBeneficiario { get; set; }
    }
}
