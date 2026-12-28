using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Interface
{
    public interface IUtilidades
    {
        public DateTime ObtenerFechaColombia();
        public string ObtenerUsuario();
        public byte[] DescargarExcelCifrado(DataTable datos, string passwordCifrado, string nombreArchivo);
        public string ObtenerDescripcionEnumerable(Enum valor);
        public string ReemplazarNumerosPorEspacio(string texto);
    }
}
