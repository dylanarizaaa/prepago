using System.ComponentModel;

namespace _6.TransaccionesTransversal.Enumerables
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
        [Description("PA")]
        PA = 5,
    }
}

