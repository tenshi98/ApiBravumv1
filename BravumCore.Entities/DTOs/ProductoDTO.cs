using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class ProductoDTO
    {
        public int IdPlato { get; set; }
        public int IDComercio { get; set; }
        public string Nombre { get; set; }
        public string Foto { get; set; }
        public string Descripcion { get; set; }
        public string NombredeFantasiaInterno { get; set; }
        public int ControlaInventario { get; set; }
        public int Orden { get; set; }

        public bool Checked { get; set; }
        public int Precio { get; set; }
        public bool TieneOferta { get; set; }
        public int TipoOferta { get; set; }
        public int ValorOferta { get; set; }

        public List<IngredientesDTO> Ingredientes { get; set;  }

        public List<CualidadesDePlatos> Cualidades { get; set; }

        public CategoriasPlatoDTO Categorias { get; set; }
    }
}
