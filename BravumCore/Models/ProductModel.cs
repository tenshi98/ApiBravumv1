using BravumCore.Data.Implementations;
using BravumCore.Data.Interfaces;
using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace BravumCore.Models
{
    public class ProductModel
    {
        IProductosService model = ProductoService.Instance;

        public string AgregarRestaurante(ProductoDTO data)
        {
            var response = model.CreaPlatos(data);
            return response;
        }

        public List<ProductoDTO> ListaProductos()
        {
            var response = model.ListaProductos();
            return response;
        }

        public List<ProductoDTO> BuscaProductos(int id, string palabra)
        {
            var response = model.BuscaProductos(id, palabra);
            return response;
        }

        public bool AgregaIngredientes(IngredientesDTO data)
        {
            var response = model.AgregaIngredientes(data);
            return response;
        }

        public bool EditarPlatos(ProductoDTO data, int idRestaurant)
        {
            var response = model.EditarPlatos(data, idRestaurant);
            return response;
        }

        public bool AsignarCualidadesFuncionales(CualidadesGenerales data)
        {
            return model.AsignarCualidadesFuncionales(data);
        }

        public bool EditaPlatoCarta(ProductoDTO data)
        {
            var response = model.EditaPlatoCarta(data);
            return response;
        }
        public bool EliminaPlatos(int IdPlato)
        {
            var response = model.EliminaPlatos(IdPlato);
            return response;
        }

        public List<IngredientesModel> ListaIngredientes(int IdClasificacion)
        {
            var response = model.ListaIngredientes(IdClasificacion);
            return response;
        }

        public bool CrearModificador(Modificadores data)
        {
            var response = model.CreaModificador(data);
            return response;
        }

        public List<Modificadores> ListaModificadores(int IdSucursal)
        {
            var response = model.ListaModificadores(IdSucursal);
            return response;
        }

        public List<IngredienteMaestro> ListaIngredientesMaestro()
        {
            var response = model.ListaIngredientesMaestro();
            return response;
        }

        public bool CrearSubReceta(SubReceta data)
        {
            var response = model.CrearSubReceta(data);
            return response;
        }

        public List<SubReceta> ListaSubReceta()
        {
            var response = model.ListaSubReceta();
            return response;
        }

        public List<IngredienteMaestro> ListaCategoriaIngredientes()
        {
            var response = model.ListaCategoriaIngredientes();
            return response;
        }

        public List<CategoriaDTO> ListaCategorias()
        {
            var response = model.ListaCategorias();
            return response;
        }

        public List<TipoOfertaComercialDTO> ListaTipoOfertaComercial()
        {
            var response = model.ListaTipoOfertaComercial();
            return response;
        }

        public void SetImages(byte[] fotos)
        {
            var image = ConvertImageToBase64(fotos);



            string ruta = String.Concat(@"C:\\Inetpub\\vhosts\\bravum.cl\\images.bravum.cl\\images\\", DateTime.Now.ToString(), "_msd", ".jpeg");
            model.Base64ToImage(image, ruta);

        }

        public string ConvertImageToBase64(byte[] imageData)
        {
            // Convertir los datos de la imagen a Base64
            string base64String = Convert.ToBase64String(imageData);

            return base64String;
        }
        public bool imagen()
        {
            var response = model.Imagenes();
            return response;
        }

    }
}