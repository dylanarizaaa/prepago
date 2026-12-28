using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestGeneracionQRCredibanco
    {
        public RequestGeneracionQRCredibanco()
        {
            Origen = new();
        }
        public int IdBanco { get; set; }
        public long IdTransaccionQR { get; set; }
        public decimal Total { get; set; }

        public ConceptoOrigen Origen { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class ConceptoOrigen
    {
        public string? OrigenSolicitud { get; set; }
        public string? CodidoUnico { get; set; }
    }
}
