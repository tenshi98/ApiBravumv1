using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class RestaurantDTO
    {
        public int IDTipoComercio { get; set; }
        public decimal IdPais { get; set; }
        public int TipoVAT { get; set; }
        public string NumeroVAT { get; set; }
        public string NombreComercio { get; set; }
        public string MarcaComercial { get; set; }
        public string Logo { get; set; }
        public int AtiendePublico { get; set; }
        public string GiroComercial { get; set; }
        public string Lema { get; set; }
        public int EstadoEnPlataforma { get; set; }
        public string MensajeEnCatalogo { get; set; }
        public string AvisoEnCatalogos { get; set; }
        public int Venta { get; set; }
        public string Direcion { get; set; }
        public string Longitud { get; set; }
        public string Latitud { get; set; }
        public string Detalles { get; set; }
        public string Correo { get; set; }
        public int TelefonoFijo { get; set; }
        public int TelefonoMovil { get; set; }
        public string PaginaWeb { get; set; }
        public List<TipoOfertaComercialDTO> Oferta { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaTermino { get; set; }
    }
}
