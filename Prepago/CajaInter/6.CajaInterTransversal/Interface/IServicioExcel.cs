namespace _6.CajaInterTransversal.Interface
{
    public interface IServicioExcel
    {
        Task<string> SubirArchivoExcelAsync(byte[] contenido, string prefijoNombreArchivo);
    }
}
