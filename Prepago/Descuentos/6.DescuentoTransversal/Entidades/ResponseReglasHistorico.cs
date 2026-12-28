using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class ResponseReglasHistorico : ResponseReglasDescuento
    {
        public DateTime? FechaGestion { get; set; }
    }
}
