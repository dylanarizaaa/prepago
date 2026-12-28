using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Entidades
{
    public class RequestEliminarUsuarioNotificacion
    {
        [Required]
        public List<UsuarioAEliminar> UsuariosNotificacion { get; set; }
    }

    public class UsuarioAEliminar
    {
        public ushort Id { get; set; }
        public string Correo { get; set; }
    }
}
