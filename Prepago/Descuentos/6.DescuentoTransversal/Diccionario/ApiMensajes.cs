using _6.DescuentoTransversal.Enumerables;

namespace _6.DescuentoTransversal.Diccionario
{
    public static class ApiMensajes
    {
        public static readonly IReadOnlyDictionary<EnumMensajes, string?> Routes = new Dictionary<EnumMensajes, string?>()
        {
            { EnumMensajes.SinDatos, "El cuerpo de la solicitud no puede estar vacío." },
            { EnumMensajes.ErrorCreacionDiaAnterior, "No es posible agregar reglas de descuento automático para días anteriores del día actual." },
            { EnumMensajes.ErrorCreacionDiaActual, "No se pueden agregar reglas de descuento automático para el día actual" },
            { EnumMensajes.ErrorFechaVigenciaInicioMayorFechaVigenciaFin, "La fecha de vigencia 'desde' no puede ser mayor a la fecha de vigencia 'hasta'" },
            { EnumMensajes.ErrorPorcentajeEnCero,"El valor del descuento debe ser mayor a cero"},
            { EnumMensajes.ErrorRangoNegativo, "El rango de descuento no puede ser negativo" },
            { EnumMensajes.ErrorRangoInvalido, "El rango de descuento inicial no debe ser mayor al rango de descuento final" },
            { EnumMensajes.ErrorCantidadReglas, "No se puede agregar más de {0} rangos de descuentos automáticos" },
            { EnumMensajes.ErrorReglaDuplicada, "Ya existe una regla con los mismos rangos y porcentaje de descuentos" },
            { EnumMensajes.DescripcionErrorReglaDuplicada, "Regla duplicada" },
            { EnumMensajes.ErrorReglaExistente, "No es posible repetir rangos de descuento" },
            { EnumMensajes.DescripcionReglaExistente, "Ya existe una regla creada con estos datos" },
            { EnumMensajes.ExitoReglasValidadas, "Las reglas de descuento automático han sido validadas correctamente" },
            { EnumMensajes.CrecionReglaExitosa, "Regla creada con éxito" },
            { EnumMensajes.ErrorCreacionRegla, "Error al crear la regla de descuento automático" },
            { EnumMensajes.ErrorSolapamientoRangosInterno, "Error solapamiento entre los rangos dentro de la misma solicitud" },
            { EnumMensajes.DescripcionSolapamientoRangosInterno, "Los rangos no pueden solaparse" },
            { EnumMensajes.ErrorSolapamientoReglaActiva, "Se encontró solapamiento con una regla activa en la BD" },
            { EnumMensajes.DescripcionSolapamientoReglaActiva, "Una de las nuevas reglas se solapa con una regla existente" }
        };
    }
}

