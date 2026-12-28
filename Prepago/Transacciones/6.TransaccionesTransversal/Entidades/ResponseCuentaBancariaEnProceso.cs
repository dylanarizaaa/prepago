using _6.TransaccionesTransversal.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseCuentaBancariaEnProceso
    {
        public long? IdSolicitudTransferencia { get; set; }
        public long? IdMovimiento { get; set; }
        public string? BancoTransferencia { get; set; }
        public string? TipoCuentaTransferencia { get; set; }
        public string? NumeroCuentaTransferencia { get; set; }
        public string? DocumentoClienteTransferencia { get; set; }
        public short IdEstadoMovimiento { get; set; }
    }
}
