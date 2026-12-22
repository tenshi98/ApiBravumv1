using BravumCore.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class CartaDTO : CreateMenuDTO
    {
        public int idCarta { get; set; }
        public bool check { get; set; }
        public List<ListaSecciones> secciones { get; set; }
        public List<OfertasDTO> Ofertas { get; set; }
    }

    public class ListaSecciones
    {
        public int numSecc { get; set; }
        public List<SeccionesModel> Secciones { get; set; }
    }
}
