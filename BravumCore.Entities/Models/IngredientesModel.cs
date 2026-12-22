using BravumCore.Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.Models
{
    public class IngredientesModel
    {
        public int IdClasificacion { get; set; }
        public string Nombre { get; set; }
        public List<IngredientesDTO> ingredientes { get; set; }
    }
}
