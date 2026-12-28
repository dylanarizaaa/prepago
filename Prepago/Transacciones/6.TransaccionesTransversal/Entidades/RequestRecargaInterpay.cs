using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestRecargaInterpay
    {
        [Required]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [Required]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        public string NumeroDocumento { get; set; }
       
        [Required]
        public long IdentificadorDestino { get; set; }

        [Required]
        public decimal ValorRecarga { get; set; }

        public EnumMetodoPagoPayzen? MetodoPago { get; set; }
    }
}
