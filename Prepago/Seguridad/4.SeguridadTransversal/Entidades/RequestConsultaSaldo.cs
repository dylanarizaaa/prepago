using _4.SeguridadTransversal.Entidades.Enumerables;

namespace _4.SeguridadTransversal.Entidades.Entidades
{
    public class RequestConsultaSaldo
    {
        public EnumTipoDocumento TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public EnumTipoPrepago TipoPrepago { get; set; }
    }
}
