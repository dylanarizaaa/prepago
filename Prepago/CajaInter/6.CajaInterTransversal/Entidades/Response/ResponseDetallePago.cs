using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseDetallePago
    {
        [Description("Descripción (Guia,Empaque)")]
        public string? T { get; set; }
        [Description("Valor")]
        public string? V { get; set; }
    }
}
