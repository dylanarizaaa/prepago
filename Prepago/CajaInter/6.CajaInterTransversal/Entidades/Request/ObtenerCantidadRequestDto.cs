
namespace _6.CajaInterTransversal.Entidades.Request
{
    public class ObtenerCantidadRequestDto
    {

        public string? idCliente { get; set; }
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFin { get; set; }
        public List<RangoFechasExcluidosDTO>? rangoFechasExcluidos { get; set; }
    }

    public class RangoFechasExcluidosDTO
    {
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFin { get; set; }
    }
}
