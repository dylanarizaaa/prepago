
namespace _6.DescuentoTransversal.Entidades.Integraciones
{
    public class RespuestaTokenKeyCloack
    {
        public string AccessToken { get; set; }
        public long ExpiresIn { get; set; }
        public long RefreshExpiresIn { get; set; }
        public string RefreshToken { get; set; }
        public string TokenType { get; set; }
        public string IdToken { get; set; }
        public long NotBeforePolicy { get; set; }
        public Guid SessionState { get; set; }
        public string Scope { get; set; }
    }
}
