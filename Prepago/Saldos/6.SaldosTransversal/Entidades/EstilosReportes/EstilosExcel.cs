using NPOI.SS.UserModel;

namespace _6.SaldosTransversal.Entidades.EstilosReportes
{
    public class EstilosExcel
    {
        public ICellStyle Titulo { get; set; } = null!;
        public ICellStyle Encabezado { get; set; } = null!;
        public ICellStyle ValorCentrado { get; set; } = null!;
        public ICellStyle Moneda { get; set; } = null!;
        public ICellStyle Normal { get; set; } = null!;
        public ICellStyle Descuento { get; set; } = null!;
    }
}
