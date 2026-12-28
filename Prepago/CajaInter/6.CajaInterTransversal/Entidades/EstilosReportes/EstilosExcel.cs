using NPOI.SS.UserModel;

namespace _6.CajaInterTransversal.Entidades.EstilosReportes
{
    public class EstilosExcel
    {
        public ICellStyle Titulo { get; set; } = null!;
        public ICellStyle Encabezado { get; set; } = null!;
        public ICellStyle Normal { get; set; } = null!;
        public ICellStyle Moneda { get; set; } = null!;
        public ICellStyle Porcentaje { get; set; } = null!;
        public ICellStyle Fecha { get; set; } = null!;
    }
}
