using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class ResponseReglasDescuento
    {
        public int Numero { get; set; }
        public string Tipo { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public string UsuarioCreador { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string Estado { get; set; }
        public int Periodo { get; set; }
    }
}
