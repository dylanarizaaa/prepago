using _6.SaldosTransversal.Entidades.EstilosReportes;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace _6.SaldosTransversal.Extensiones
{
    public class ContextoGeneracionPdf : IDisposable
    {
        public PdfDocument Documento { get; }
        public PdfPage PaginaActual { get; private set; }
        public XGraphics GraficosActuales { get; private set; }
        public int YActual { get; private set; }
        public EstilosPdf Estilos { get; }

        // Limites de la página
        private readonly int _yInicialPaginaNueva;
        private readonly int _margenInferiorSeguridad;

        public ContextoGeneracionPdf(PdfDocument documento, int yInicialPrimeraPagina)
        {
            Documento = documento;
            PaginaActual = documento.AddPage();
            GraficosActuales = XGraphics.FromPdfPage(PaginaActual);
            Estilos = new EstilosPdf(PaginaActual);

            YActual = yInicialPrimeraPagina;
            _yInicialPaginaNueva = 70;
            _margenInferiorSeguridad = 100;
        }

        public bool RequiereSaltoPagina(int altoNecesario)
        {
            return YActual + altoNecesario > Estilos.AltoPagina - _margenInferiorSeguridad;
        }

        public void GenerarNuevaPagina()
        {
            GraficosActuales.Dispose();
            PaginaActual = Documento.AddPage();
            GraficosActuales = XGraphics.FromPdfPage(PaginaActual);
            YActual = _yInicialPaginaNueva;
        }

        public void AvanzarY(int pixeles)
        {
            YActual += pixeles;
        }

        public void EstablecerY(int nuevoY)
        {
            YActual = nuevoY;
        }

        public void Dispose()
        {
            GraficosActuales?.Dispose();
            GC.SuppressFinalize(this);
        }

        public void CerrarGraficos()
        {
            GraficosActuales?.Dispose();
            GraficosActuales = null!;
        }
    }
}
