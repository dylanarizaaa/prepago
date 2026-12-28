using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _6.TransaccionesTransversal.Enumerables;
using static _6.TransaccionesTransversal.Entidades.ValidacionesPersonalizadas;

namespace _6.TransaccionesTransversal.Entidades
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
