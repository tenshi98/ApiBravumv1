using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using BravumCore.Models;
using Newtonsoft.Json.Linq;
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
    public class RestaurantController : ApiController
    {
        RestaurantModel model = new RestaurantModel();
        [HttpPost]
        [Route("Restaurant/{idUsuario}")]
        public IHttpActionResult Agregar(RestaurantDTO data, int idUsuario)
        {
            var response = model.AgregarRestaurante(data, idUsuario);

            return Ok(response);
        }

        [HttpGet]
        [Route("Restaurant/{idUsuario}")]
        public IHttpActionResult Lista(int idUsuario)
        {
            var response = model.ListaRestaurante(idUsuario);

            return Ok(response);
        }

        [HttpPost]
        [Route("EditarRestaurant/{IdComercio}/{idUsuario}")]
        public IHttpActionResult ActualizarRestaurante(RestaurantDTO data, int IdComercio, int idUsuario)
        {
            var response = model.ActualizarRestaurante(data, IdComercio, idUsuario);

            return Ok(response);
        }


        [HttpGet]
        [Route("EliminarRestaurant/{IdComercio}")]
        public IHttpActionResult EliminarRestaurant(int IdComercio)
        {
            var response = model.EliminarRestaurant(IdComercio);

            return Ok(response);
        }

        [HttpPost]
        [Route("Sucursal")]
        public IHttpActionResult AgregarSucursal(SucursalDTO info)
        {
            var response = model.AgregaSucursal(info);

            return Ok(response);
        }

        [HttpGet]
        [Route("Sucursal/{id}")]
        public IHttpActionResult ListaSucursal(int id)
        {
            var response = model.ListaSucursales(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("EditarSucursal/{IdComercio}")]
        public IHttpActionResult ActualizarSucursal(SucursalDTO info, int IdComercio)
        {
            var response = model.ActualizarSucursal(info, IdComercio);

            return Ok(response);
        }


        [HttpGet]
        [Route("EliminarSucursal/{IdComercio}")]
        public IHttpActionResult EliminarSucursal(int IdComercio)
        {
            var response = model.EliminarSucursal(IdComercio);

            return Ok(response);
        }

        [HttpPost]
        [Route("CartaMenu/{IdSucursal}")]
        public IHttpActionResult AgreggaCartaMenu(CreateMenuDTO data, int IdSucursal)
        {
            var response = model.CreaCartaMenu(data, IdSucursal);
            return Ok(response);
        }


        [HttpPost]
        [Route("EditarCartaMenu/{IdSucursal}")]
        public IHttpActionResult EditarCartaMenu(CartaDTO data, int IdSucursal)
        {
            var response = model.EditarCartaMenu(data, IdSucursal);
            return Ok(response);
        }

        [HttpGet]
        [Route("CartaMenu/{idRestaurant}/{language}/{idCarta}")]
        public IHttpActionResult ListaCartaMenu(int idRestaurant, string language, int idCarta)
        {
            var response = model.ListaCartaMenu(idRestaurant, language, idCarta);
            return Ok(response);
        }

        [HttpGet]
        [Route("CartaMenuCliente/{idRestaurant}/{idCarta}")]
        public IHttpActionResult ListaCartaMenuCliente(int idRestaurant, int idCarta)
        {
            var response = model.ListaCartaMenuCliente(idRestaurant, idCarta);
            return Ok(response);
        }

        [HttpGet]
        [Route("DetalleCarta/{idCarta}")]
        public IHttpActionResult ListaCarta(int idCarta)
        {
            var response = model.ListaCarta(idCarta);
            return Ok(response);
        }

        [HttpGet]
        [Route("BorraCartaMenu/{id}")]
        public IHttpActionResult EliminaCartaMenu(int id)
        {
            var response = model.EliminaCartaMenu(id);
            return Ok(response);
        }

        [HttpPost]
        [Route("EditaInformacionCartaMenu")]
        public IHttpActionResult EditaInformacionCartaMenu(CartaDTO data)
        {
            var response = model.EditaInformacionCartaMenu(data);
            return Ok(response);
        }

        [HttpPost]
        [Route("CrearOfertas")]
        public IHttpActionResult AgregaOferta(OfertasDTO data)
        {
            var response = model.AgregaOferta(data);
            return Ok(response);
        }

        //List<OfertasDTO> ListarOfertas()
        [HttpGet]
        [Route("ListarOfertas")]
        public IHttpActionResult ListarOfertas()
        {
            var response = model.ListarOfertas();
            return Ok(response);
        }

        //ListaCualidades
        [HttpGet]
        [Route("ListaCualidades")]
        public IHttpActionResult ListaCualidades()
        {
            var response = model.ListaCualidades();
            return Ok(response);
        }

        //ListaUnidades
        [HttpGet]
        [Route("ListaUnidades")]
        public IHttpActionResult ListaUnidades()
        {
            var response = model.ListaUnidades();
            return Ok(response);
        }

        //CreaCualidad(CualidadDTO data)
        [HttpPost]
        [Route("CreaCualidad/{op}")]
        public IHttpActionResult CreaCualidad(CualidadDTO data, int op)
        {
            var response = model.CreaCualidad(data, op);
            return Ok(response);
        }

        [HttpGet]
        [Route("TabladeTablas/{IdTabla}")]
        public IHttpActionResult ListadoTabladeTablas(int IdTabla)
        {
            var response = model.ListadoTabladeTablas(IdTabla);
            return Ok(response);
        }

        [HttpGet]
        [Route("ValidaRut/{rut}")]
        public IHttpActionResult ValidaRut(string rut)
        {
            var response = model.ValidaRut(rut);
            return Ok(response);
        }

        [HttpGet]
        [Route("Restaurantes/Carta")]
        public IHttpActionResult restaurantesCarta()
        {
            var response = model.restaurantesCarta();
            return Ok(response);
        }

        [HttpGet]
        [Route("Icons")]
        public IHttpActionResult GetIcons()
        {
            var response = model.GetIcons();
            return Ok(response);
        }

        [HttpGet]
        [Route("DetalleRestaurant/{id}")]
        public IHttpActionResult DetalleRestaurante(int id)
        {
            var response = model.DetalleRestaurante(id);
            return Ok(response);
        }
    }
}
