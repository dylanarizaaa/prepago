using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Diccionario
{
    public static class DicNotificaciones
    {
        public static readonly IReadOnlyDictionary<EnumNotificaciones, string?> Mensajes = new Dictionary<EnumNotificaciones, string?>()
        {
            { EnumNotificaciones.SeguridadInterPayEmail, "Seguridad Interpay - OTP Transaccional Email" },
            { EnumNotificaciones.SeguridadInterPaySms, "Seguridad Interpay - OTP Transaccional Sms" }
        };
    }

    public enum EnumNotificaciones
    {
        SeguridadInterPayEmail,
        SeguridadInterPaySms
    }
}
