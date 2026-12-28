namespace _6.CajaInterTransversal.Interface
{
    public interface IAwsServicio
    {
        Task<bool> SubirArchivo(string nombreClave, Stream archivo, string tipoContenido,string? nombreBucket = null);
    }
}
