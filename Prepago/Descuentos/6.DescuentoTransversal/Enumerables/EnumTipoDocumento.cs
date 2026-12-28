using System.ComponentModel;

namespace _6.DescuentoTransversal.Enumerables
{
    public enum EnumTipoDocumento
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
