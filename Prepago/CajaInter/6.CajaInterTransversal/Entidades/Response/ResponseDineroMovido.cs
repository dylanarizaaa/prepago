using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseDineroMovido
    {
        [Display(Name = "Fecha desde")]
        public DateTime FechaInicio { get; set; }
        [Display(Name = "Fecha hasta")]
        public DateTime FechaFin { get; set; }
        [Display(Name = "ID Movimiento")]
        public long? IdMovimiento { get; set; }
        public short IdEstado { get; set; }
        public string Estado { get; set; }
        public decimal Valor { get; set; }
        public decimal Porcentaje { get; set; }
    }
}
