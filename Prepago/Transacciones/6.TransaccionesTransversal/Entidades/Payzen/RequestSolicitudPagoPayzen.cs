using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades.Payzen
{
    public class RequestSolicitudPagoPayzen
    {
        public string IdOrigenPago { get; set; } = string.Empty;
        public string? IdCentroServicio { get; set; } = string.Empty;
        public string? IdentificadorPosApp { get; set; } = string.Empty;
        public string? TokenSignalRPos { get; set; } = string.Empty;
        public string? IdPrefactura { get; set; } = null;
        public string IdMedioPago { get; set; } = string.Empty;
        public string TipoMoneda { get; set; } = string.Empty;
        public long Valor { get; set; }
        public string? TipoCanal { get; set; } = string.Empty;
        public string? Celular { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string? NumeroGuia { get; set; } = string.Empty;
        public string? IdMovimientoPrepago { get; set; } = string.Empty;
        public string? NumeroDocumento { get; set; } = string.Empty;
        public int? MetodoPago { get; set; }
    }
}
