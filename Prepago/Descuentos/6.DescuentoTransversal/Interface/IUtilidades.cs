using System.Data;

namespace _6.DescuentoTransversal.Interface
{
    public interface IUtilidades
    {
        public DateTime ObtenerFechaColombia();
        public int ObtenerIdAplicacion();
        public string ObtenerUsuario();
        public string ObtenerDescripcionEnumerable(Enum valor);
        public string ReemplazarNumerosPorEspacio(string texto);
        public byte[] GenerarExcel(DataTable datos);
        public byte[] GenerarPDF(DataTable datos);
        public byte[] ComprimirArchivo(byte[] archivo, string nombreArchivo, string passwordCifrado);
        string ObtenerNombreMes(DateTime fecha, int mesesAdicionales = 0);
        string Decrypt(string cipherText);

    }
}
