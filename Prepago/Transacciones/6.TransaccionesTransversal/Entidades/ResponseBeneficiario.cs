using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class ResponseBeneficiario
    {
        public long IdBeneficiario { get; set; }
        public long IdCuentaPrepago { get; set; }
        public string NumeroDocumento { get; set; }
        public string IdTipoDocumento { get; set; } = null!;
        public string PrimerNombre { get; set; } = null!;
        public string? SegundoNombre { get; set; }
        public string PrimerApellido { get; set; } = null!;
        public string? SegundoApellido { get; set; }
        public string NumeroCuentaBancaria { get; set; } = null!;
        public string MascaraNumeroCuentaBancaria { get; set; } = null!;
        public string CodigoEntidad { get; set; } = null!;
        public string NombreEntidad { get; set; } = null!;
        public sbyte IdTipoCuentaBancaria { get; set; }
        public string TipoCuentaBancaria { get; set; }
        public string UsuarioCreacion { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
        public string? UsuarioModificacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public sbyte Estado { get; set; }
    }
}
