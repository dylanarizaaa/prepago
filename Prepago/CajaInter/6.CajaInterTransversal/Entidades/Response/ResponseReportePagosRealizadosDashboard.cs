using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseReportePagosRealizadosDashboard
    {
        public string Banco { get; set; }
        public decimal ValorTotal { get; set; }
        public int TotalRegistros { get; set; }
    }
}
