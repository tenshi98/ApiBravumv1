using BravumCore.Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.Models
{
    public class CartaModel
    {
        public int IdCarta { get; set; }
        public string ImagenPrincipal { get; set; }
        public string NombreRestaurant { get; set; }
        public string FuenteNombre { get; set; }
        public string DescripcionRestaurant { get; set; }
        public string FuenteDescripcion { get; set; }
        public string ImagenCabecera { get; set; }
        public string ColorCabecera { get; set; }
        public List<SeccionesModel> Secciones { get; set; }
    }
}
