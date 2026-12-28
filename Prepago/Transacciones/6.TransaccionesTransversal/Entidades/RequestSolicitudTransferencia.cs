using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.TransaccionesTransversal.Entidades
{
    public class RequestSolicitudTransferencia
    {
        public RequestSolicitudTransferencia()
        {
            RegistrosCausacion = new();
            InformacionBancoBeneficiario = new();
        }
        public string? TipoOrdenCXP { get; set; }
        public string? NumeroOrdenCXP { get; set; }
        public string? NumeroIdentificacion { get; set; }
        public DateTime FechaCausacion { get; set; }
        public string? DescripcionCausacion { get; set; }
        public int DiasPlazo { get; set; }
        public string? IdPaisCausacion { get; set; }
        public string? IdCiudadCausacion { get; set; }
        public List<RegistroCausacion> RegistrosCausacion { get; set; }
        public string? IdTipoIdBeneficiario { get; set; }
        public string? NumeroIdBeneficiario { get; set; }
        public string? PrimerApellidoBeneficiario { get; set; }
        public string? PrimerNombreBeneficiario { get; set; }
        public string? NombresBeneficiario { get; set; }
        public string? DireccionBeneficiario { get; set; }
        public string? TelefonoBeneficiario { get; set; }
        public string? CorreoElectronicoBeneficiario { get; set; }
        public InformacionBancoBeneficiario InformacionBancoBeneficiario { get; set; }
    }

    public class RegistroCausacion
    {
        public int Registro { get; set; }
        public string? DescripcionCausacion { get; set; }
        public string? IdSucursal { get; set; }
        public string? NombreSucursal { get; set; }
        public string? IdCentroCostos { get; set; }
        public string? NombreCentroCostos { get; set; }
        public string? IdClasificador1 { get; set; }
        public string? NombreClasificador1 { get; set; }
        public string? IdClasificador2 { get; set; }
        public string? NombreClasificador2 { get; set; }
        public string? IdClasificador3 { get; set; }
        public string? NombreClasificador3 { get; set; }
        public int ValorCausacion { get; set; }
        public int ValorDescuento { get; set; }
        public int BaseImpuestos { get; set; }
        public int PorcentajeIva { get; set; }
        public int ValorIva { get; set; }
        public int PorcentajeReteFuente { get; set; }
        public int ValorReteFuente { get; set; }
        public int PorcentajeReteIva { get; set; }
        public int ValorReteIva { get; set; }
        public int PorcentajeReteIca { get; set; }
        public int ValorReteIca { get; set; }
        public int NetoCausacion { get; set; }
    }

    public class InformacionBancoBeneficiario
    {
        public string? NumeroCuentaBancariaBen { get; set; }
        public int TipoCuentaBancoBen { get; set; }
        public string? IdBancoBen { get; set; }
    }
}
