using PdfSharp.Fonts;
using System.Reflection;

namespace _6.SaldosTransversal.Extensiones
{
    public class ResolutorFuentesExtension : IFontResolver
    {
        private static readonly Dictionary<string, byte[]> _fontCache = new(StringComparer.OrdinalIgnoreCase);
        private static readonly object _lock = new();

        public byte[]? GetFont(string faceName)
        {
            if (_fontCache.TryGetValue(faceName, out byte[]? cachedFont))
            {
                return cachedFont;
            }

            lock (_lock)
            {
                if (_fontCache.TryGetValue(faceName, out byte[]? doubleCheckFont))
                {
                    return doubleCheckFont;
                }

                Assembly assembly = Assembly.GetExecutingAssembly();
                string recurso = $"_6.SaldosTransversal.Fuentes.{faceName}";

                using Stream? stream = assembly.GetManifestResourceStream(recurso)
                    ?? throw new Exception($"No se encontró el recurso incrustado: {recurso}");

                using MemoryStream ms = new();
                stream.CopyTo(ms);

                byte[] fontBytes = ms.ToArray();
                _fontCache[faceName] = fontBytes;

                return fontBytes;
            }
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (familyName.Equals("Prospero", StringComparison.OrdinalIgnoreCase))
            {
                if (isBold) return new FontResolverInfo("Prospero-Bold.ttf");
                return new FontResolverInfo("Prospero-Regular.ttf");
            }

            if (familyName.Equals("ProsperoSB", StringComparison.OrdinalIgnoreCase))
            {
                if (isItalic) return new FontResolverInfo("Prospero-SemiBoldItalic.ttf");
                return new FontResolverInfo("Prospero-SemiBold.ttf");
            }

            return new FontResolverInfo("Prospero-Regular.ttf");
        }
    }
}
