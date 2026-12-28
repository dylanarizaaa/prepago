using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _6.TransaccionesTransversal.Enumerables;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestInactivarBeneficiario : RequestUsuarioInterPay
    {
        public long IdBeneficiario { get; set; }

        [StringLength(20)]
        public string? CodigoOtp { get; set; }
    }
}
