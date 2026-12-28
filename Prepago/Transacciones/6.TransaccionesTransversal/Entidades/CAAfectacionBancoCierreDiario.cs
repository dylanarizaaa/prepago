using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class CAAfectacionBancoCierreDiario
    {
        public decimal ValorTransaccion { get; set; }
        public EnumTipoMovimiento TipoMovimiento { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string NumeroAprobacion { get; set; }
        public string FranquiciaAprobacion { get; set; }
    }
}
