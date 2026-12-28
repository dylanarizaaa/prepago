using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Diccionario
{
    public static class DicNotificaciones
    {
        public static readonly IReadOnlyDictionary<EnumNotificaciones, string?> Mensajes = new Dictionary<EnumNotificaciones, string?>()
        {
            { EnumNotificaciones.InformeDescuento, "Portal Financiero - Informe Descuentos Inter Pay" },
        };
    }
}
