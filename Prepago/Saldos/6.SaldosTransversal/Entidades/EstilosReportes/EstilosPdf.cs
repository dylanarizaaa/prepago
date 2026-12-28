using _6.SaldosTransversal.Enumerables;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace _6.SaldosTransversal.Entidades.EstilosReportes
{
    public class EstilosPdf
    {
        public double AnchoPagina { get; }
        public double AltoPagina { get; }

        public const double MargenIzquierdo = 40;
        public const double MargenDerecho = 40;

        private readonly Dictionary<EnumReportesTipoLetra, XFont> _fuentes;
        private readonly Dictionary<EnumReportesColores, XBrush> _pincelesCache;
        private readonly Dictionary<EnumReportesColores, XPen> _lapicesCache;

        public List<DefinicionColumnaPdf> ColumnasTabla { get; }

        public EstilosPdf(PdfPage page)
        {
            AnchoPagina = page.Width.Point;
            AltoPagina = page.Height.Point;

            _fuentes = new Dictionary<EnumReportesTipoLetra, XFont>
            {
                { EnumReportesTipoLetra.TituloPrincipal,   new("Prospero", 16, XFontStyleEx.Bold) },
                { EnumReportesTipoLetra.Saldo,             new("Prospero", 20, XFontStyleEx.Bold) },
                { EnumReportesTipoLetra.EtiquetaPrincipal, new("Prospero", 12, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.EtiquetaValor,     new("ProsperoSB", 12, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.EtiquetaSaldo,     new("ProsperoSB", 12, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.EtiquetaDescuento, new("ProsperoSB", 12, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.EncabezadoTabla,   new("ProsperoSB", 11, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.CeldaResaltada,    new("ProsperoSB", 10, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.Normal,            new("Prospero", 10, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.NormalTitulo,      new("Prospero", 10, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.Paginacion,        new("Prospero", 8, XFontStyleEx.Regular) },
                { EnumReportesTipoLetra.LogoInterPay,      new("ProsperoSB", 20, XFontStyleEx.Regular) }
            };

            Dictionary<EnumReportesColores, XColor> coloresBases = new()
            {
                { EnumReportesColores.TextoPrincipal,  XColors.Black },
                { EnumReportesColores.TextoSecundario, XColor.FromArgb(114, 114, 114) },
                { EnumReportesColores.TextoInvertido,  XColors.White },
                { EnumReportesColores.AcentoDescuento, XColor.FromArgb(3, 84, 135) },
                { EnumReportesColores.MarcaPrincipal,  XColor.FromArgb(37, 105, 179) },
                { EnumReportesColores.FondoEncabezado, XColor.FromArgb(235, 235, 235) },
                { EnumReportesColores.FondoFooter,     XColor.FromArgb(24, 25, 26) },
                { EnumReportesColores.Bordes,          XColor.FromArgb(200, 200, 200) },
                { EnumReportesColores.TextoFuerte,     XColor.FromArgb(24, 25, 26) },
                { EnumReportesColores.TextoPaginacion, XColor.FromArgb(0, 0, 0) }
            };

            _pincelesCache = [];
            _lapicesCache = [];
            foreach (KeyValuePair<EnumReportesColores, XColor> color in coloresBases)
            {
                _pincelesCache.Add(color.Key, new XSolidBrush(color.Value));
                _lapicesCache.Add(color.Key, new XPen(color.Value, 0.5));
            }

            ColumnasTabla = ConfigurarColumnas(AnchoPagina);
        }

        private static List<DefinicionColumnaPdf> ConfigurarColumnas(double anchoPagina)
        {
            return
            [
                new DefinicionColumnaPdf { Titulo = "Movimiento",     InicioX = 45,  Ancho = 200 - 45, Alineacion = XStringFormats.CenterLeft },
                new DefinicionColumnaPdf { Titulo = "Fecha",          InicioX = 200, Ancho = 250 - 200, Alineacion = XStringFormats.CenterLeft },
                new DefinicionColumnaPdf { Titulo = "Guía",           InicioX = 250, Ancho = 310 - 250, Alineacion = XStringFormats.CenterLeft },
                new DefinicionColumnaPdf { Titulo = "Valor",          InicioX = 310, Ancho = 390 - 310, Alineacion = XStringFormats.CenterLeft },
                new DefinicionColumnaPdf { Titulo = "Estado",         InicioX = 390, Ancho = 465 - 390, Alineacion = XStringFormats.CenterLeft },
                new DefinicionColumnaPdf { Titulo = "ID Transacción", InicioX = 465, Ancho = anchoPagina - 40 - 465, Alineacion = XStringFormats.CenterLeft }
            ];
        }

        public XFont Fuente(EnumReportesTipoLetra tipo) => _fuentes[tipo];
        public XBrush Pincel(EnumReportesColores rol) => _pincelesCache[rol];
        public XPen Lapiz(EnumReportesColores rol) => _lapicesCache[rol];
    }

    public class DefinicionColumnaPdf
    {
        public string Titulo { get; set; } = string.Empty;
        public double InicioX { get; set; }
        public double Ancho { get; set; }
        public XStringFormat Alineacion { get; set; } = XStringFormats.CenterLeft;
    }
}
