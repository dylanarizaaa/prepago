using _6.DescuentoTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestPaginarDescuentos : RequestPaginarDatos
    {
        public int NumeroIdentificacion { get; set; }
        public EnumTipoDocumento TipoIdentificacion { get; set; }
    }
}
