using _6.DescuentoTransversal.Enumerables;
using System.ComponentModel.DataAnnotations;

namespace _6.DescuentoTransversal.Entidades.ProyeccionDescuento
{
    public class RequestEvaluarBeneficiosCliente : RequestDatosUsuario
    {
        [Required]
        public EnumConceptoDescuento Concepto { get; set; }
    }
}
