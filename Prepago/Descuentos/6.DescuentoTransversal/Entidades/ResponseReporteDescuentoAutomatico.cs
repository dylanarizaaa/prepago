using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class ResponseReporteDescuentoAutomatico
    {
        public string Mes { get; set; }
        [Display(Name = "Año")]
        public string Anio { get; set; }
        [Display(Name = "Rango Envío")]
        public string RangoEnvios { get; set; }
        public string Descuento { get; set; }
        public string Estado { get; set; }

    }
}
