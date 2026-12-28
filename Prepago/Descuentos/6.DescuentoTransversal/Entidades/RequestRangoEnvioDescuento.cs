using System.ComponentModel.DataAnnotations;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestRangoEnvioDescuento
    {
        [Required]
        public DateTime FechaVigenciaDesde { get; set; }

        public DateTime FechaVigenciaHasta { get; set; }

        public bool ConfirmarAnulacion {  get; set; }

        [Required]
        public int IdFormaDescuento { get; set; }

        [Required]
        public short Periodicidad { get; set; }

        [Required]
        public short DiasPeriodo { get; set; }

        public List<RequestRangos> Rangos { get; set; } = [];
    }
}
