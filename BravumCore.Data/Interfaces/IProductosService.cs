using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Data.Interfaces
{
    public interface IProductosService
    {
        string CreaPlatos(ProductoDTO data);
        List<ProductoDTO> ListaProductos();
        bool AgregaIngredientes(IngredientesDTO data);
        List<IngredientesModel> ListaIngredientes(int IdClasificacion);
        bool EditarPlatos(ProductoDTO data, int idRestaurant);
        bool AsignarCualidadesFuncionales(CualidadesGenerales data);
        bool EditaPlatoCarta(ProductoDTO data);
        bool EliminaPlatos(int IdPlato);
        List<ProductoDTO> BuscaProductos(int id, string palabra);
        bool CreaModificador(Modificadores data);
        List<Modificadores> ListaModificadores(int IdSucursal);

        List<IngredienteMaestro> ListaIngredientesMaestro();


        //SUBRECETAS
        bool CrearSubReceta(SubReceta data);

        List<SubReceta> ListaSubReceta();

        List<IngredienteMaestro> ListaCategoriaIngredientes();

        List<CategoriaDTO> ListaCategorias();

        List<TipoOfertaComercialDTO> ListaTipoOfertaComercial();

        bool Imagenes();
        void Base64ToImage(string base64String, string ruta);
    }
}
