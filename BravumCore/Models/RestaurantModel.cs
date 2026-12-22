using BravumCore.Data.Implementations;
using BravumCore.Data.Interfaces;
using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BravumCore.Models
{
    public class RestaurantModel
    {
        IRestaurantService model = RestaurantService.Instance;

        public bool AgregarRestaurante(RestaurantDTO data, int idUsuario)
        {
            var response = model.AgregarRestaurante(data, idUsuario);
            return response;
        }

        public List<RestaurantesDTO> ListaRestaurante(int idUsuario)
        {
            var response = model.ListaRestaurante(idUsuario);
            return response;
        }
        public bool ActualizarRestaurante(RestaurantDTO data, int IdComercio, int idUsuario)
        {
            var response = model.ActualizarRestaurante(data, IdComercio, idUsuario);
            return response;
        }

        public bool EliminarRestaurant(int IdComercio)
        {
            var response = model.EliminarRestaurant(IdComercio);
            return response;
        }

        public bool AgregaSucursal(SucursalDTO data)
        {
            var response = model.AgregaSucursal(data);
            return response;
        }

        public bool ActualizarSucursal(SucursalDTO data, int IdComercio)
        {
            var response = model.ActualizaSucursal(data, IdComercio);
            return response;
        }

        public bool EliminarSucursal(int IdComercio)
        {
            var response = model.EliminarSucursal(IdComercio);
            return response;
        }

        public List<SucursalesDTO> ListaSucursales(int id)
        {
            var response = model.ListaSucursales(id);
            return response;
        }


        public bool CreaCartaMenu(CreateMenuDTO data, int IdSucursal)
        {
            var response = model.AgregaCartaMenu(data, IdSucursal);
            return response;
        }

        public CartaDTO EditarCartaMenu(CartaDTO data, int IdSucursal)
        {
            var response = model.EditarCartaMenu(data, IdSucursal);
            return response;
        }

        public List<CartaDTO> ListaCartaMenu(int IdSucursal, string language, int idCarta)
        {
            var response = model.ListaCartaMenu(IdSucursal, language, idCarta);
            return response;
        }

        public List<CartaDTO> ListaCartaMenuCliente(int IdSucursal, int idCarta)
        {
            var response = model.ListaCartaMenuCliente(IdSucursal, idCarta);
            return response;
        }

        public CartaDTO ListaCarta(int idCarta)
        {
            var response = model.ListaCarta(idCarta, 0);
            return response;
        }

        public bool EliminaCartaMenu(int id)
        {
            var response = model.EliminaCartaMenu(id);
            return response;
        }

        public bool EditaInformacionCartaMenu(CartaDTO data)
        {
            var response = model.EditaInformacionCartaMenu(data);
            return response;
        }
        //bool AgregaOferta(OfertasDTO data)
        public bool AgregaOferta(OfertasDTO data)
        {
            var response = model.AgregaOferta(data);
            return response;
        }

        //List<OfertasDTO> ListarOfertas()
        public List<OfertasDTO> ListarOfertas()
        {
            var response = model.ListarOfertas();
            return response;
        }

        //List<CualidadesFuncionalesDTO> ListaCualidades()
        public List<CualidadesFuncionalesDTO> ListaCualidades()
        {
            var response = model.ListaCualidades();
            return response;
        }

        //List<UnidadesDeMedidaDTO> ListaUnidades()
        public List<UnidadesDeMedidaDTO> ListaUnidades()
        {
            var response = model.ListaUnidades();
            return response;
        }

        //bool CreaCualidad(CualidadDTO data)
        public sameQuality CreaCualidad(CualidadDTO data, int op)
        {
            var response = model.CreaCualidad(data, op);
            return response;
        }

        public List<TabladeTablasDTO> ListadoTabladeTablas(int IdTabla)
        {
            var response = model.ListadoTabladeTablas(IdTabla);
            return response;
        }

        public bool ValidaRut(string rut)
        {
            var response = model.ValidaRut(rut);
            return response;
        }

        public RestaurantCartaMenu restaurantesCarta()
        {
            var response = model.restaurantesCarta();
            return response;
        }

        public List<IconsDTO> GetIcons()
        {
            var response = model.GetIcons();
            return response;
        }

        public RestaurantDTO DetalleRestaurante(int id)
        {
            var response = model.DetalleRestaurante(id);
            return response;
        }
    }
}