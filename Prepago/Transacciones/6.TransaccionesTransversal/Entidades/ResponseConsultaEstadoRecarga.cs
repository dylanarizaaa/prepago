using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseConsultaEstadoRecarga
    {
        public long IdMovimiento { get; set; }
        public EnumEstadoMovimiento EstadoRecarga { get; set; }
    }
}
