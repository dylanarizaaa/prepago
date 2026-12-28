namespace _6.SaldosTransversal.Utilidades
{
    public interface IUtilidades
    {
        public string DesencriptarCuentaBancaria(string transitmessage);
        public Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);
        public Task<T> SolicitarTokenKeycloak<T>(Func<string, Task<T>> accionPeticion);
    }
}
