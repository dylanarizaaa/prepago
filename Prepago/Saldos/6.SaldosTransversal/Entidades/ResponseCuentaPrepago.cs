using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.SaldosTransversal.Entidades
{
    public class ResponseCuentaPrepago
    {
        public long IdCuentaPrepago { get; set; }
        public string? Correo { get; set; }
        public string? Celular { get; set; }
        public bool TieneCuentaPrepago { get; set; }
        public bool TieneCuentaCorreo { get; set; }
        public bool TieneCuentaCelular { get; set; }
    }
}
