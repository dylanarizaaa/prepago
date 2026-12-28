using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseClientePrepagoBasico: RequestClientePrepago
    {
        public long IdPrepagoCliente { get; set; }
        public string? IUC { get; set; }

        public string? Email { get; set; }

    }

}
