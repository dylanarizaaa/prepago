using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseSolicituTransferencia
    {
        public string? NumeroOrdenCXP { get; set; }
        public string? CodigoCTP { get; set; }
        public string? Status { get; set; }
        public string? Message { get; set; }
    }
}
