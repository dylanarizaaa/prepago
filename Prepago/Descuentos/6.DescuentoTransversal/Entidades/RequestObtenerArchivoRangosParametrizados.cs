using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _6.DescuentoTransversal.Enumerables;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestObtenerArchivoRangosParametrizados
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EnumFormatoArchivo FormatoArchivo { get; set; }
    }
}
