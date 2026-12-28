using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseInformacionGuia
    {
        public decimal Valor { get; set; }
        public string Guia { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public short TipoPrepago { get; set; }
        public long IdPrepagoCliente { get; set; }
    }
}
