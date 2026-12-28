using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestGeneracionQR
    {
        [Required]
        public EnumTipoDocumento TipoDocumento { get; set; }
        
        [Required]
        public string? NumeroDocumento { get; set; }

        [Required]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [Required]
        public int IdBanco { get; set; }
        
        [Required]
        public decimal Total { get; set; }      
    }
}
