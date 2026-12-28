using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _4.SeguridadTransversal.Entidades.Enumerables;
using static _4.SeguridadTransversal.Entidades.ValidacionesPersonalizadas;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class RequestAnulacion
    {
        [RequiredIf(nameof(TipoDocumento), 0)]
        public EnumTipoDocumento TipoDocumento { get; set; }

        [Required]
        public string? NumeroDocumento { get; set; }

        [RequiredIf(nameof(TipoPrepago), 0)]
        public EnumTipoPrepago TipoPrepago { get; set; }

        [StringLength(100)]
        public string? NumeroGuia { get; set; }
    }
}
