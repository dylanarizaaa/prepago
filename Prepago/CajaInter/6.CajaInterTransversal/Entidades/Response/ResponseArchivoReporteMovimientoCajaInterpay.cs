using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class ResponseArchivoReporteMovimientoCajaInterpay
    {
        public DateOnly Fecha { get; set; }
        public TimeOnly Hora { get; set; }

        [Display(Name = "Tipo movimiento")]
        public string TipoMovimiento { get; set; }

        [Display(Name = "Tipo documento")]
        public string TipoDocumento { get; set; }
        public string Cedula { get; set; }
        
        [Display(Name = "Nombre cliente")]
        public string NombreCliente { get; set; }
        public decimal Valor { get; set; }
        public string Naturaleza { get; set; }
        public string? DetallePago { get; set; }
        [Display(Name = "ID Aprobación")]
        public string? IdAprobacion { get; set; }
        [Display(Name = "ID Transacción")]
        public string? IdTransaccion { get; set; }
    }

}
