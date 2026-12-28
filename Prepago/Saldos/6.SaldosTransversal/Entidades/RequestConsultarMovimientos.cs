using System.ComponentModel.DataAnnotations;
using _6.SaldosTransversal.Enumerables;

namespace _6.SaldosTransversal.Entidades
{
    public class RequestConsultarMovimientos : RequestDatosUsuario
    {
        public int? Pagina { get; set; }
        public int? CantidadRegistros { get; set; }
        public DateTime? FechaInicio { get; set; } = null;
        public DateTime? FechaFinal { get; set; } = null;
        [StringLength(100)]
        public string? IdTiposMovimiento { get; set; } = null;
        [Required]
        public bool DescargarArchivo { get; set; }
        public EnumTipoArchivo? TipoArchivo { get; set; }
        [StringLength(100)]
        public string? EstadoMovimiento { get; set; } = null;
    }
}
