using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class TokenSolicitud
    {
        [Required]
        [StringLength(100)]
        public string? Usuario { get; set; }

        [Required]
        [StringLength(255)]
        public string? Password { get; set; }
    }
}
