using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestCancelarCodigoQR : RequestConsultaCodigoQR
    {
        public bool Expirado { get; set; }
    }
}
