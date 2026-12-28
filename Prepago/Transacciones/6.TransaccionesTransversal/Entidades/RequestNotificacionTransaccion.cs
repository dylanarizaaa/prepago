using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using _6.TransaccionesTransversal.Enumerables;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestNotificacionTransaccion
    {
        public RequestNotificacionTransaccion()
        {
            DatosTransaccion = new();
            CodigoCPT = string.Empty;
        }

        [Required]
        public string? NumeroOrdenCXP { get; set; }

        [Required]
        public string CodigoCPT { get; set; }

        [Required]
        [StringLength(100)]
        public string? NumeroTransaccion { get; set; }

        [StringLength(100)]
        public string? LotePago { get; set; }

        public DatosTransaccion DatosTransaccion { get; set; }
    }

    public class DatosTransaccion
    {
        [Required]
        [StringLength(100)]
        public string? Valor { get; set; }

        [Required]
        public EnumEstadoTransferencia Estado { get; set; }

        [Required]
        [StringLength(50)]
        public string? Documento { get; set; }

        [Required]
        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(50)]
        public string? CuentaDestino { get; set; }

        [StringLength(50)]
        public string? EntidadDestino { get; set; }

        [StringLength(50)]
        public string? TipoDeCuenta { get; set; }
        public DateTime FechaGrabacion { get; set; }

        [StringLength(255)]
        public string? MotivoRechazo { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; }
    }
}
