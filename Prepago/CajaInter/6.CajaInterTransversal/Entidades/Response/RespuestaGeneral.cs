using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Entidades.Response
{
    public class RespuestaGeneral<T>
    {
        public bool Error { get; set; }
        public string? Mensaje { get; set; }
        public T? Resultado { get; set; }
        public int StatusCode { get; set; }
        public string? Descripcion { get; set; }
    }
}
