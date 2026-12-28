using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class Respuesta<T>
    {
        public bool OperacionExitosa { get; set; }
        public string? Mensaje { get; set; }
        public List<string> Errores { get; set; }
        public T? Resultado { get; set; }
    }
}
