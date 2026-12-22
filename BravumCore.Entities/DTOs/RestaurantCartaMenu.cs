using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class RestaurantCartaMenu
    {
        public int IdComercio { get; set; }
        public string NombreComercio { get; set; }
        public string Direccion { get; set; }
        public string Imagen { get; set; }
        public List<CartaDTO> Menus { get; set; }
    }
}
