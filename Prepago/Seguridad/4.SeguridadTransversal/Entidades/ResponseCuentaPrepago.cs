namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class ResponseCuentaPrepago
    {
        public long IdCuentaPrepago { get; set; }
        public string? Correo { get; set; }
        public string? Celular { get; set; }
        public bool TieneCuentaPrepago { get; set; }
        public bool TieneCuentaCorreo { get; set; }
        public bool TieneCuentaCelular { get; set; }
    }
}
