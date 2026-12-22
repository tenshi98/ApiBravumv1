using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Data.Interfaces
{
    public interface IRestaurantService
    {
        bool AgregarRestaurante(RestaurantDTO data, int idUsuario);
        List<RestaurantesDTO> ListaRestaurante(int idUsuario);
        RestaurantDTO DetalleRestaurante(int id);
        bool ActualizarRestaurante(RestaurantDTO data, int IdComercio, int idUsuario);
        bool EliminarRestaurant(int IdComercio);

        bool AgregaSucursal(SucursalDTO data);
        bool ActualizaSucursal(SucursalDTO data, int IdSucursal);
        bool EliminarSucursal(int IdSucursal);
        List<SucursalesDTO> ListaSucursales(int id);
        bool AgregaCartaMenu(CreateMenuDTO data, int IdSucursal);
        CartaDTO EditarCartaMenu(CartaDTO data, int IdSucursal);
        List<CartaDTO> ListaCartaMenu(int IdSucursal, string language, int idCarta);
        List<CartaDTO> ListaCartaMenuCliente(int IdSucursal, int idCarta);
        CartaDTO ListaCarta(int idCarta, int idSucursal);

        bool EliminaCartaMenu(int id);

        bool EditaInformacionCartaMenu(CartaDTO data);

        bool AgregaOferta(OfertasDTO data);

        List<OfertasDTO> ListarOfertas();

        List<CualidadesFuncionalesDTO> ListaCualidades();

        List<UnidadesDeMedidaDTO> ListaUnidades();

        sameQuality CreaCualidad(CualidadDTO data, int op);

        List<TabladeTablasDTO> ListadoTabladeTablas(int IdTabla);

        bool ValidaRut(string rut);

        RestaurantCartaMenu restaurantesCarta();

        List<IconsDTO> GetIcons();
    }
}
