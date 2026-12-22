 using BravumCore.Entities.DTOs;
using BravumCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace BravumCore.Controllers
{
    [RoutePrefix("api")]
    [EnableCors("*",       // Origin
                 "Accept, Origin, Content-Type", // Request headers
                 "POST, GET",                         // HTTP methods
                 PreflightMaxAge = 600             // Preflight cache duration
           )]
    public class ProductsController : ApiController
    {
        ProductModel model = new ProductModel();

        [HttpPost]
        [Route("Producto")]
        public IHttpActionResult AgregaPlato(ProductoDTO data)
        {
            var response = model.AgregarRestaurante(data);
            return Ok(response);
        }

        [HttpGet]
        [Route("Producto")]
        public IHttpActionResult ListaPlatos()
        {
            var response = model.ListaProductos();
            return Ok(response);
        }

        [HttpGet]
        [Route("Platos/{id}/{palabra}")]
        public IHttpActionResult BuscaProductos(int id, string palabra = "")
        {
            var response = model.BuscaProductos(id, palabra);
            return Ok(response);
        }

        [HttpPost]
        [Route("EditarPlatos/{idRestaurant}")]
        public IHttpActionResult EditarPlatos(ProductoDTO data, int idRestaurant)
        {
            var response = model.EditarPlatos(data, idRestaurant);
            return Ok(response);
        }

        //AsignarCualidadesFuncionales(CualidadesGenerales data)
        [HttpPost]
        [Route("AsignarCualidadesFuncionales")]
        public IHttpActionResult AsignarCualidadesFuncionales(CualidadesGenerales data)
        {
            var response = model.AsignarCualidadesFuncionales(data);
            return Ok(response);
        }

        [HttpPost]
        [Route("EditarPlatoCarta")]
        public IHttpActionResult EditarPlatoCarta(ProductoDTO data)
        {
            var response = model.EditaPlatoCarta(data);
            return Ok(response);
        }

        [HttpGet]
        [Route("EliminaPlatos/{IdPlato}")]
        public IHttpActionResult EliminaPlatos(int IdPlato)
        {
            var response = model.EliminaPlatos(IdPlato);
            return Ok(response);
        }

        [HttpPost]
        [Route("Ingredientes")]
        public IHttpActionResult AgregaIngredientes(IngredientesDTO data)
        {
            var response = model.AgregaIngredientes(data);
            return Ok(response);
        }

        [HttpGet]
        [Route("Ingredientes/{IdClasificacion}")]
        public IHttpActionResult ListaIngredientes(int IdClasificacion)
        {
            var response = model.ListaIngredientes(IdClasificacion);
            return Ok(response);
        }

        [HttpPost]
        [Route("Modificadores")]
        public IHttpActionResult Modificadores(Modificadores data)
        {
            var response = model.CrearModificador(data);
            return Ok(response);
        }

        [HttpGet]
        [Route("Modificadores/{IdSucursal}")]
        public IHttpActionResult ListaModificadores(int IdSucursal)
        {
            var response = model.ListaModificadores(IdSucursal);
            return Ok(response);
        }
        
        [HttpGet]
        [Route("IngredientesMaestro")]
        public IHttpActionResult IngredientesMaestro()
        {
            var response = model.ListaIngredientesMaestro();
            return Ok(response);
        }

        [HttpPost]
        [Route("CrearSubReceta")]
        public IHttpActionResult CrearSubReceta(SubReceta data)
        {
            var response = model.CrearSubReceta(data);
            return Ok(response);
        }

        [HttpGet]
        [Route("ListaSubReceta")]
        public IHttpActionResult ListaSubReceta()
        {
            var response = model.ListaSubReceta();
            return Ok(response);
        }

        [HttpGet]
        [Route("CategoriaIngredientes")]
        public IHttpActionResult ListaCategoriaIngredientes()
        {
            var response = model.ListaCategoriaIngredientes();
            return Ok(response);
        }

        //List<CategoriaDTO> ListaCategorias() 
        [HttpGet]
        [Route("ListaCategorias")]
        public IHttpActionResult ListaCategorias()
        {
            var response = model.ListaCategorias();
            return Ok(response);
        }


        //List<CategoriaDTO> ListaCategorias() 
        [HttpGet]
        [Route("ListaTipoOfertaComercial")]
        public IHttpActionResult ListaCListaTipoOfertaComercialategorias()
        {
            var response = model.ListaTipoOfertaComercial();
            return Ok(response);
        }

        //List<CategoriaDTO> ListaCategorias() 
        [HttpGet]
        [Route("Imagen")]
        public IHttpActionResult Imagen()
        {
            var response = model.imagen();
            return Ok(response);
        }


        [HttpPost]
        [Route("ImagenesMsd")]
        public IHttpActionResult Images(byte[] fotos)
        {
            model.SetImages(fotos);
            return Ok();
        }

    }
}
