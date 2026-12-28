using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _6.TransaccionesTransversal.Enumerables;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestCuentaBancariaEnProceso
    {
        [Required]
        public string TipoDocumento { get; set; }
        [Required]
        public string NumeroDocumento { get; set; }
        [Required]
        public EnumTipoPrepago TipoPrepago { get; set; }
    }
}
