using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico
{
    public class RequestConteoEnviosInterpay
    {
        [Required(ErrorMessage = "La fecha inicial del periodo es obligatoria.")]
        public DateTime FechaInicialPeriodo { get; set; }

        [Required(ErrorMessage = "La fecha final del periodo es obligatoria.")]
        public DateTime FechaFinalPeriodo { get; set; }

        [Required(ErrorMessage = "La lista de usuarios es obligatoria.")]
        [MinLength(1, ErrorMessage = "El lote debe contener al menos un usuario.")]
        public List<UsuarioConteoEnviosInterpay> Usuarios { get; set; }
    }
}
