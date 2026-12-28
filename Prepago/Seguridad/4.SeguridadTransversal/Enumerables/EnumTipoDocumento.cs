using System.ComponentModel;

namespace _4.SeguridadTransversal.Entidades.Enumerables
{
    public enum EnumTipoDocumento : short
    {
        [Description("Cédula de Ciudadanía")]
        CC = 1,
        [Description("Cédula de Extranjería")]
        CE = 2,
        [Description("Nit")]
        NI = 3,
        [Description("Tarjeta de Identidad")]
        TI = 4,
    }
}

