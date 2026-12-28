using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.DescuentoTransversal.Interface
{
    public interface IRedisCacheServicio
    {
        public Task GuardarDatos<T>(string llave, T datos, TimeSpan tiempoExpiracion);
        public Task<T?> ObtenerDatos<T>(string llave);
    }
}
