using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.SeguridadNegocio.Interface
{
    public interface INegocioDescuento
    {
        Task<RespuestaGeneral<ResponseClienteDescuento>?> ConsultarDescuentoCliente(string numeroDocumento, EnumTipoDocumento tipoDocumento);
    }
}
