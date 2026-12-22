using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class OfertasDTO
    {
        public int Id { get; set; }
        public int IdComercio { get; set; }
        public string NombrePromocion { get; set; }
        public string DetallePromocion { get; set; }
        public string TipoComercio { get; set; }
        public int TipoOferta { get; set; }
        public decimal DescuentoOferta { get; set; }
        public string FechadeInicio { get; set; }
        public string FechadeTermino { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public int TipoPeriodicidad { get; set; }
        public int Periodicidad { get; set; }
        public List<ProductoDTO> Platos { get; set; }
    }
}
