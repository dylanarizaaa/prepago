using _6.DescuentoTransversal.Enumerables;

namespace _6.DescuentoTransversal.Diccionario
{
    public static class DicNotificaciones
    {
        public static readonly IReadOnlyDictionary<EnumNotificaciones, string?> Mensajes = new Dictionary<EnumNotificaciones, string?>()
        {
            { EnumNotificaciones.CreacionReglasDescuento, "Correo Interpay Notificacion Creacion Reglas" },
            { EnumNotificaciones.CambioEstadoReglasDescuento, "Correo Interpay Notificacion Aprobacion Reglas" },
        };
    }
}
