using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Enumerables
{
    public enum EnumEstadoHistorialEjecucion : short
    {
        [Description("Pendiente")]
        Pendiente = 1,
        [Description("En proceso")]
        EnProceso = 2,
        [Description("Procesado")]
        Procesado = 3,
        [Description("Cancelado")]
        Cancelado = 4,
        [Description("Fallido")]
        Fallido = 5
    }
    //summary 
    //Clase para enviar los estados activos para la búsqueda 
    public static class EstadosBusquedaHistorial {
        public static readonly short[] EstadoActivosBusqueda = {

            (short)EnumEstadoHistorialEjecucion.Procesado,
            (short)EnumEstadoHistorialEjecucion.Fallido,
            (short)EnumEstadoHistorialEjecucion.EnProceso
        };
    }
}
