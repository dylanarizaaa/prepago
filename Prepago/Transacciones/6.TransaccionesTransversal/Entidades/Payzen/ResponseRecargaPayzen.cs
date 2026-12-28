using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades.Payzen
{
    //aqs DTO que representa la respuesta del servicio de recarga Payzen
    public class ResponseRecargaPayzen
    {
        public long IdMovimiento { get; set; }
        public EnumEstadoMovimiento EstadoRecarga { get; set; }
        public string? FormToken { get; set; }
        public short TiempoExpiracion { get; set; }
        public short TiempoIntervaloConsulta { get; set; }
    }
}
