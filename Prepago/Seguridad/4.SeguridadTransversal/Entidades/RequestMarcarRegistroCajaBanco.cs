using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class RequestMarcarRegistroCajaBanco
    {
        public List<string> ListaIdSolicitudCxP { get; set; }
        public ulong Estado { get; set; }
    }
}
