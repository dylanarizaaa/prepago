using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Enumerables
{
    public enum EnumTipoDocumentoNovasoft
    {
        [Description("Cédula de Ciudadanía")]
        CC = 01,
        [Description("Cédula de Extranjería")]
        CE = 02,
        [Description("Tarjeta de Identidad")]
        TI = 03,
        [Description("Número Unico de Identificación Personal")]
        NUIP = 04,
        [Description("Pasaporte")]
        PA = 06,
        [Description("Nit")]
        NIT = 10,
    }
}                           