using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.CajaInterTransversal.Generico
{
    public class ResultadoPaginado<T>(List<T> lista, int elementos, int numeroPagina, int tamanioPagina)
    {
        public int PaginaActual { get; set; } = numeroPagina;
        public int TotalPaginas { get; set; } = (int)Math.Ceiling(elementos / (double)tamanioPagina);
        public int TamanioPagina { get; set; } = tamanioPagina;
        public int TotalElementos { get; set; } = elementos;
        public List<T> ListaResultado { get; set; } = lista;
        public bool ExistePaginaPrevia => PaginaActual > 1;
        public bool ExistePaginaSiguiente => PaginaActual < TotalPaginas;
        public int? NumeroPaginaPrevia => ExistePaginaPrevia ? PaginaActual - 1 : null;
        public int? NumeroPaginaSiguiente => ExistePaginaSiguiente ? PaginaActual + 1 : null;

        public static ResultadoPaginado<T> CrearPaginado(IEnumerable<T> lista, int numeroPagina, int tamanioPagina, int elementos)
        {
            return new ResultadoPaginado<T>((List<T>)lista, elementos, numeroPagina, tamanioPagina);
        }
    }
}
