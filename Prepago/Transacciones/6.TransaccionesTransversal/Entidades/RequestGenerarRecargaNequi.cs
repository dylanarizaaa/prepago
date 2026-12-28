using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestGenerarRecargaNequi
    {
        public string NumeroTelefono {  get; set; }
        public decimal Valor {  get; set; }
        public string Usuario { get; set; }
        public string NumeroDocumento { get; set; }
    }
}
