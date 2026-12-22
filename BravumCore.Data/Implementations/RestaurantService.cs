using BravumCore.Data.Interfaces;
using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using BravumCore.Model;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Vml.Office;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BravumCore.Data.Implementations
{
    public class RestaurantService : IRestaurantService
    {
        private static RestaurantService instance;

        private string rutaImagenes = ConfigurationManager.AppSettings["urlProduct"].ToString();

        private string[] objLanguages = { "en", "fr", "it", "zh", "ar", "de", "pt" };
        private TraslateAPI traslateAPI = new TraslateAPI();
        private IProductosService modelProduct = ProductoService.Instance;

        private RestaurantService()
        {
        }
        public static RestaurantService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new RestaurantService();
                }
                return instance;
            }
        }
        public bool AgregarRestaurante(RestaurantDTO data, int idUsuario)///
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    //Genera Id de contactibilida
                    Contactabilidad contactibilidad = new Contactabilidad();
                    contactibilidad.TipoContactabilidad = 1;
                    context.Contactabilidads.Add(contactibilidad);
                    context.SaveChanges();

                    //INGRESA Direccion
                    Direccion direccion = new Direccion();
                    direccion.IdContactabilidad = contactibilidad.IdContactabilidad;
                    direccion.Direccion1 = data.Direcion;
                    direccion.IdPais = "1";
                    direccion.CodigoPostal = "0";
                    direccion.IndicacionesAdicionales = data.Detalles;
                    direccion.DepartamentoOficina = data.Detalles;
                    direccion.Latitud = data.Latitud;
                    direccion.Logitud = data.Longitud;
                    context.Direccions.Add(direccion);
                    context.SaveChanges();

                    //Ingresa Correos
                    Email email = new Email();
                    email.IdContactabilidad = contactibilidad.IdContactabilidad;
                    email.DirecciondeCorreo = data.Correo;
                    context.Emails.Add(email);
                    context.SaveChanges();

                    //Ingresa Telefonos
                    Telefono telefonoFijo = new Telefono();
                    telefonoFijo.IdContactabilidad = contactibilidad.IdContactabilidad;
                    telefonoFijo.CodigoTelefonoPais = 56;
                    telefonoFijo.NumerodeTelefono = data.TelefonoFijo;
                    context.Telefonos.Add(telefonoFijo);
                    context.SaveChanges();

                    Telefono telefonoMovil = new Telefono();
                    telefonoMovil.IdContactabilidad = contactibilidad.IdContactabilidad;
                    telefonoMovil.CodigoTelefonoPais = 569;
                    telefonoMovil.NumerodeTelefono = data.TelefonoMovil;
                    context.Telefonos.Add(telefonoMovil);
                    context.SaveChanges();

                    WebSite web = new WebSite();
                    web.IdContactabilidad = contactibilidad.IdContactabilidad;
                    web.URL = data.PaginaWeb;
                    context.WebSites.Add(web);
                    context.SaveChanges();

                    //Ingresa Comercio
                    ComercioSucursalesGrupo restaurant = new ComercioSucursalesGrupo();
                    restaurant.IdTipoComercio = data.IDTipoComercio;
                    restaurant.PaisVAT = data.IdPais;
                    restaurant.TipodeVAT = data.TipoVAT;
                    restaurant.NumeroVAT = data.NumeroVAT;
                    restaurant.NombreComercio = data.NombreComercio;
                    restaurant.MarcaComercial = data.MarcaComercial;
                    restaurant.Logo = data.Logo;
                    restaurant.AtiendePublico = data.AtiendePublico;
                    restaurant.GiroComercial = data.GiroComercial;
                    restaurant.Lema = data.Lema;
                    restaurant.EstadoenPlataforma = data.EstadoEnPlataforma;
                    restaurant.MensajeenCatalogo = data.MensajeEnCatalogo;
                    restaurant.AvisoenCatálogos = Equals(data.AvisoEnCatalogos, null) ? "**" : data.AvisoEnCatalogos;
                    restaurant.FechaInicio = Equals(data.AvisoEnCatalogos, null) ? DateTime.Now : data.FechaInicio;
                    restaurant.FechaTermino = Equals(data.AvisoEnCatalogos, null) ? DateTime.Now : data.FechaTermino;
                    restaurant.Venta = data.Venta;
                    restaurant.IdOferta = 0;
                    restaurant.Estatus = true;
                    restaurant.IdUsuario = idUsuario;

                    context.ComercioSucursalesGrupoes.Add(restaurant);
                    context.SaveChanges();

                    //Ingresa tabla ContactibilidadComercio
                    ContactabilidadComercio contactabilidadComercio = new ContactabilidadComercio();
                    contactabilidadComercio.IdComercio = restaurant.IdComercio;
                    contactabilidadComercio.IdContactabilidad = contactibilidad.IdContactabilidad;
                    context.ContactabilidadComercios.Add(contactabilidadComercio);
                    context.SaveChanges();

                    foreach (var item in data.Oferta)
                    {
                        OfertaComercial oferta = new OfertaComercial();
                        oferta.IdComercio = restaurant.IdComercio;
                        oferta.IdOferta = item.id;

                        context.OfertaComercials.Add(oferta);
                        context.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool ActualizarRestaurante(RestaurantDTO data, int IdComercio, int idUsuario)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    ComercioSucursalesGrupo restaurant = new ComercioSucursalesGrupo();
                    restaurant.IdComercio = IdComercio;
                    restaurant.IdTipoComercio = data.IDTipoComercio;
                    restaurant.PaisVAT = data.IdPais;
                    restaurant.TipodeVAT = data.TipoVAT;
                    restaurant.NumeroVAT = data.NumeroVAT;
                    restaurant.NombreComercio = data.NombreComercio;
                    restaurant.MarcaComercial = data.MarcaComercial;
                    restaurant.Logo = data.Logo;
                    restaurant.AtiendePublico = data.AtiendePublico;
                    restaurant.GiroComercial = data.GiroComercial;
                    restaurant.Lema = data.Lema;
                    restaurant.EstadoenPlataforma = data.EstadoEnPlataforma;
                    restaurant.MensajeenCatalogo = data.MensajeEnCatalogo;
                    restaurant.AvisoenCatálogos = Equals(data.AvisoEnCatalogos, null) ? "**" : data.AvisoEnCatalogos; ;
                    restaurant.FechaInicio = Equals(data.AvisoEnCatalogos, null) ? DateTime.Now : data.FechaInicio;
                    restaurant.FechaTermino = Equals(data.AvisoEnCatalogos, null) ? DateTime.Now : data.FechaTermino;
                    restaurant.Venta = data.Venta;
                    restaurant.IdOferta = 0;
                    restaurant.Estatus = true;
                    restaurant.IdUsuario = idUsuario;

                    context.ComercioSucursalesGrupoes.Add(restaurant);
                    context.Entry(restaurant).State = System.Data.Entity.EntityState.Modified;

                    context.SaveChanges();

                    context.SPELIMINA_OFERTA_COMERCIAL(IdComercio);

                    foreach (var item in data.Oferta)
                    {
                        OfertaComercial oferta = new OfertaComercial();
                        oferta.IdComercio = restaurant.IdComercio;
                        oferta.IdOferta = item.id;

                        context.OfertaComercials.Add(oferta);
                        context.SaveChanges();
                    }


                    context.SPEDITA_INFORMACION_RESTAURANT(IdComercio, data.Direcion, data.Longitud, data.Latitud, data.Detalles, data.Correo, data.TelefonoFijo, data.TelefonoMovil, data.PaginaWeb);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool EliminarRestaurant(int IdComercio)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    context.SPELIMINA_RESTAURANT(IdComercio);
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool AgregaSucursal(SucursalDTO data)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    AtributosComercio sucursal = new AtributosComercio();
                    sucursal.IdComercio = data.IdComercio;
                    sucursal.NombreSucursal = data.NombreSucursal;
                    sucursal.Aforo = data.Aforo;
                    sucursal.NumerodeMesas = data.Mesas;
                    sucursal.ReparticionPropina = data.ReparticionPropina;
                    sucursal.EstadoenlaPlataforma = data.EstadoenlaPlataforma;
                    sucursal.Delivery = data.Delivery;
                    sucursal.TakeAway = data.TakeAway;
                    sucursal.EstacionamientoPropio = Equals(data.Estacionamiento_Propio, true) ? 1 : 0;
                    sucursal.Terraza = Equals(data.Terraza, true) ? 1 : 0;
                    sucursal.PetFriendly = Equals(data.PetFriendly, true) ? 1 : 0;
                    sucursal.DietasEspeciales = Equals(data.DietasEspeciales, true) ? 1 : 0;
                    sucursal.MediosdePago = Equals(data.MediosdePago, true) ? 1 : 0;
                    sucursal.Imagen = data.Imagen;
                    sucursal.ImagenxSucursal = data.ImagenxSucursal;
                    sucursal.Direccion = data.Direccion;
                    sucursal.DepartamentoOficina = data.DepartamentoOficina;
                    sucursal.Longitud = data.Longitud;
                    sucursal.Latitud = data.Latitud;
                    sucursal.Estatus = true;

                    context.AtributosComercios.Add(sucursal);
                    context.SaveChanges();

                    foreach (var item in data.Horarios)
                    {
                        Horarios_Sucursal horario = new Horarios_Sucursal();
                        horario.IdSucursal = sucursal.IdRegistro;
                        horario.HoraInicio = item.HoraInicio;
                        horario.HoraFin = item.HoraFin;
                        horario.Estatus = true;
                        foreach (var dia in item.Dias)
                        {
                            switch (dia.Dia)
                            {
                                case "L":
                                    horario.Lunes = dia.Valor;
                                    break;
                                case "M":
                                    horario.Martes = dia.Valor;
                                    break;
                                case "MI":
                                    horario.Miercoles = dia.Valor;
                                    break;
                                case "J":
                                    horario.Jueves = dia.Valor;
                                    break;
                                case "V":
                                    horario.Viernes = dia.Valor;
                                    break;
                                case "S":
                                    horario.Sabado = dia.Valor;
                                    break;
                                case "D":
                                    horario.Domingo = dia.Valor;
                                    break;
                            }
                        }

                        context.Horarios_Sucursal.Add(horario);
                        context.SaveChanges();
                    }

                    foreach(var item in data.ListaCartas)
                    {
                        RelacionAtributosComercioCatalogo relacionAtributosComercio = new RelacionAtributosComercioCatalogo();
                        relacionAtributosComercio.IdAtributoComercio = sucursal.IdRegistro;
                        relacionAtributosComercio.IdCatalogo = item;

                        context.RelacionAtributosComercioCatalogoes.Add(relacionAtributosComercio);
                        context.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool ActualizaSucursal(SucursalDTO data, int IdSucursal)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    AtributosComercio sucursal = new AtributosComercio();
                    sucursal.IdRegistro = IdSucursal;
                    sucursal.IdComercio = data.IdComercio;
                    sucursal.NombreSucursal = data.NombreSucursal;
                    sucursal.Aforo = data.Aforo;
                    sucursal.NumerodeMesas = data.Mesas;

                    sucursal.ReparticionPropina = data.ReparticionPropina;
                    sucursal.EstadoenlaPlataforma = data.EstadoenlaPlataforma;
                    sucursal.Delivery = data.Delivery;
                    sucursal.TakeAway = data.TakeAway;
                    sucursal.EstacionamientoPropio = Equals(data.Estacionamiento_Propio, true) ? 1 : 0;
                    sucursal.Terraza = Equals(data.Terraza, true) ? 1 : 0;
                    sucursal.PetFriendly = Equals(data.PetFriendly, true) ? 1 : 0;
                    sucursal.DietasEspeciales = Equals(data.DietasEspeciales, true) ? 1 : 0;
                    sucursal.MediosdePago = Equals(data.MediosdePago, true) ? 1 : 0;
                    sucursal.Imagen = data.Imagen;
                    sucursal.ImagenxSucursal = data.ImagenxSucursal;
                    sucursal.Direccion = data.Direccion;
                    sucursal.DepartamentoOficina = data.DepartamentoOficina;
                    sucursal.Longitud = data.Longitud;
                    sucursal.Latitud = data.Latitud;
                    sucursal.Estatus = true;


                    context.AtributosComercios.Add(sucursal);
                    context.Entry(sucursal).State = EntityState.Modified;
                    context.SaveChanges();

                    context.SPELIMINA_HORARIOS(IdSucursal);

                    foreach (var item in data.Horarios)
                    {
                        Horarios_Sucursal horario = new Horarios_Sucursal();
                        horario.IdSucursal = sucursal.IdRegistro;
                        horario.HoraInicio = item.HoraInicio;
                        horario.HoraFin = item.HoraFin;
                        horario.Estatus = true;
                        foreach (var dia in item.Dias)
                        {
                            switch (dia.Dia)
                            {
                                case "L":
                                    horario.Lunes = dia.Valor;
                                    break;
                                case "M":
                                    horario.Martes = dia.Valor;
                                    break;
                                case "MI":
                                    horario.Miercoles = dia.Valor;
                                    break;
                                case "J":
                                    horario.Jueves = dia.Valor;
                                    break;
                                case "V":
                                    horario.Viernes = dia.Valor;
                                    break;
                                case "S":
                                    horario.Sabado = dia.Valor;
                                    break;
                                case "D":
                                    horario.Domingo = dia.Valor;
                                    break;
                            }
                        }

                        context.Horarios_Sucursal.Add(horario);
                        context.SaveChanges();
                    }

                    context.SPELIMINA_CATALOGO_ATRIBUTOS(IdSucursal);

                    foreach (var item in data.ListaCartas)
                    {
                        RelacionAtributosComercioCatalogo relacionAtributosComercio = new RelacionAtributosComercioCatalogo();
                        relacionAtributosComercio.IdAtributoComercio = sucursal.IdRegistro;
                        relacionAtributosComercio.IdCatalogo = item;

                        context.RelacionAtributosComercioCatalogoes.Add(relacionAtributosComercio);
                        context.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool EliminarSucursal(int IdSucursal)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    context.SPELIMINA_SUCURSAL(IdSucursal);
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<RestaurantesDTO> ListaRestaurante(int idUsuario)
        {
            List<RestaurantesDTO> restaurants = new List<RestaurantesDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var response = new List<ComercioSucursalesGrupo>();

                    if(idUsuario == 0)
                    {
                        response = context.ComercioSucursalesGrupoes.Where(x => x.Estatus == true).ToList();
                    }
                    else
                    {
                        response = context.ComercioSucursalesGrupoes.Where(x => x.Estatus == true && x.IdUsuario == idUsuario).ToList();
                    }

                    foreach (var item in response)
                    {
                        List<TipoOfertaComercialDTO> oferta = new List<TipoOfertaComercialDTO>();
                        var IdContactibilidad = context.ContactabilidadComercios.Where(x => x.IdComercio == item.IdComercio).FirstOrDefault();
                        var direccion = context.Direccions.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).FirstOrDefault();
                        var email = context.Emails.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).FirstOrDefault();
                        var telefonos = context.Telefonos.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).ToList();
                        var web = context.WebSites.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).FirstOrDefault();
                        var ofertas = context.OfertaComercials.Where(x => x.IdComercio == item.IdComercio).ToList();

                        foreach (var ofert in ofertas)
                        {
                            var elemento = context.TipoOfertaComercials.Where(x => x.IdOferta == ofert.IdOferta).FirstOrDefault();
                            oferta.Add(new TipoOfertaComercialDTO
                            {
                                id = ofert.IdOferta,
                                elementName = elemento.Nombre
                            });
                        }

                        restaurants.Add(new RestaurantesDTO
                        {
                            IdComercio = item.IdComercio,
                            IDTipoComercio = item.IdTipoComercio,
                            IdPais = item.PaisVAT,
                            TipoVAT = item.TipodeVAT,
                            NumeroVAT = item.NumeroVAT,
                            NombreComercio = item.NombreComercio,
                            MarcaComercial = item.MarcaComercial,
                            Logo = item.Logo,
                            AtiendePublico = Equals(item.AtiendePublico, 1) ? 1 : 0,
                            GiroComercial = item.GiroComercial,
                            Lema = item.Lema,
                            EstadoEnPlataforma = item.EstadoenPlataforma,
                            MensajeEnCatalogo = item.MensajeenCatalogo,
                            AvisoEnCatalogos = item.AvisoenCatálogos,
                            FechaInicio = (DateTime)item.FechaInicio,
                            FechaTermino = (DateTime)item.FechaTermino,
                            Venta = item.Venta,
                            Direcion = direccion.Direccion1,
                            Longitud = direccion.Logitud,
                            Latitud = direccion.Latitud,
                            Detalles = direccion.DepartamentoOficina,
                            Correo = email.DirecciondeCorreo,
                            TelefonoFijo = telefonos[0].NumerodeTelefono,
                            TelefonoMovil = telefonos[1].NumerodeTelefono,
                            PaginaWeb = !Equals(web, null) ? web.URL : "",
                            Oferta = oferta
                        });

                    }
                }
            }
            catch (Exception ex)
            {
                restaurants.Add(new RestaurantesDTO
                {

                    NombreComercio = ex.Message

                });
            }

            return restaurants;
        }

        public RestaurantDTO DetalleRestaurante(int id)
        {
            RestaurantesDTO restaurant = new RestaurantesDTO();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var response = context.ComercioSucursalesGrupoes.Where(x => x.Estatus == true && x.IdComercio == id).ToList();
                    foreach (var item in response)
                    {
                        List<TipoOfertaComercialDTO> oferta = new List<TipoOfertaComercialDTO>();
                        var IdContactibilidad = context.ContactabilidadComercios.Where(x => x.IdComercio == item.IdComercio).FirstOrDefault();
                        var direccion = context.Direccions.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).FirstOrDefault();
                        var email = context.Emails.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).FirstOrDefault();
                        var telefonos = context.Telefonos.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).ToList();
                        var web = context.WebSites.Where(x => x.IdContactabilidad == IdContactibilidad.IdContactabilidad).FirstOrDefault();
                        var ofertas = context.OfertaComercials.Where(x => x.IdComercio == item.IdComercio).ToList();

                        foreach (var ofert in ofertas)
                        {
                            var elemento = context.TipoOfertaComercials.Where(x => x.IdOferta == ofert.IdOferta).FirstOrDefault();
                            oferta.Add(new TipoOfertaComercialDTO
                            {
                                id = ofert.IdOferta,
                                elementName = elemento.Nombre
                            });
                        }

                        restaurant.IdComercio = item.IdComercio;
                        restaurant.IDTipoComercio = item.IdTipoComercio;
                        restaurant.IdPais = item.PaisVAT;
                        restaurant.TipoVAT = item.TipodeVAT;
                        restaurant.NumeroVAT = item.NumeroVAT;
                        restaurant.NombreComercio = item.NombreComercio;
                        restaurant.MarcaComercial = item.MarcaComercial;
                        restaurant.Logo = item.Logo;
                        restaurant.AtiendePublico = Equals(item.AtiendePublico, 1) ? 1 : 0;
                        restaurant.GiroComercial = item.GiroComercial;
                        restaurant.Lema = item.Lema;
                        restaurant.EstadoEnPlataforma = item.EstadoenPlataforma;
                        restaurant.MensajeEnCatalogo = item.MensajeenCatalogo;
                        restaurant.AvisoEnCatalogos = item.AvisoenCatálogos;
                        restaurant.FechaInicio = (DateTime)item.FechaInicio;
                        restaurant.FechaTermino = (DateTime)item.FechaTermino;
                        restaurant.Venta = item.Venta;
                        restaurant.Direcion = direccion.Direccion1;
                        restaurant.Detalles = direccion.DepartamentoOficina;
                        restaurant.Correo = email.DirecciondeCorreo;
                        restaurant.TelefonoFijo = telefonos[0].NumerodeTelefono;
                        restaurant.TelefonoMovil = telefonos[1].NumerodeTelefono;
                        restaurant.PaginaWeb = !Equals(web, null) ? web.URL : "";
                        restaurant.Oferta = oferta;

                    }
                }
            }
            catch (Exception ex)
            {

            }

            return restaurant;
        }
        public List<SucursalesDTO> ListaSucursales(int id)
        {
            List<SucursalesDTO> sucursales = new List<SucursalesDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var response = context.AtributosComercios.Where(x => x.Estatus == true && x.IdComercio == id).ToList();
                    foreach (var item in response)
                    {
                        List<HorariosSucursal> horarios = new List<HorariosSucursal>();

                        var resultHorarios = context.Horarios_Sucursal.Where(x => x.IdSucursal == item.IdRegistro).ToList();

                        int index = 0;
                        foreach (var hor in resultHorarios)
                        {
                            List<Dias> dias = new List<Dias>();
                            dias.Add(new Dias
                            {
                                Dia = "L",
                                Valor = (bool)hor.Lunes
                            });
                            dias.Add(new Dias
                            {
                                Dia = "M",
                                Valor = (bool)hor.Martes
                            });
                            dias.Add(new Dias
                            {
                                Dia = "MI",
                                Valor = (bool)hor.Miercoles
                            });
                            dias.Add(new Dias
                            {
                                Dia = "J",
                                Valor = (bool)hor.Jueves
                            });
                            dias.Add(new Dias
                            {
                                Dia = "V",
                                Valor = (bool)hor.Viernes
                            });
                            dias.Add(new Dias
                            {
                                Dia = "S",
                                Valor = (bool)hor.Sabado
                            });
                            dias.Add(new Dias
                            {
                                Dia = "D",
                                Valor = (bool)hor.Domingo
                            });
                            horarios.Add(new HorariosSucursal
                            {
                                Index = index,
                                HoraInicio = hor.HoraInicio,
                                HoraFin = hor.HoraFin,
                                Dias = dias
                            });

                            index++;
                        }


                        var listaCartas = context.RelacionAtributosComercioCatalogoes.Where(x => x.IdAtributoComercio == item.IdRegistro).ToList();
                        List<int> cartas = new List<int>();

                        foreach(var itemCarta in listaCartas)
                        {
                            cartas.Add(itemCarta.IdCatalogo);
                        }

                        sucursales.Add(new SucursalesDTO
                        {
                            IdSucursal = item.IdRegistro,
                            IdComercio = item.IdComercio,
                            NombreSucursal = item.NombreSucursal,
                            Aforo = item.Aforo,
                            Mesas = item.NumerodeMesas,
                            ReparticionPropina = item.ReparticionPropina,
                            EstadoenlaPlataforma = item.EstadoenlaPlataforma,
                            Delivery = item.Delivery,
                            TakeAway = item.TakeAway,
                            Estacionamiento_Propio = Equals(item.EstacionamientoPropio, 1) ? true : false,
                            Terraza = Equals(item.Terraza, 1) ? true : false,
                            PetFriendly = Equals(item.PetFriendly, 1) ? true : false,
                            DietasEspeciales = Equals(item.DietasEspeciales, 1) ? true : false,
                            MediosdePago = Equals(item.MediosdePago, 1) ? true : false,
                            Imagen = item.Imagen,
                            ImagenxSucursal = item.ImagenxSucursal,
                            Direccion = item.Direccion,
                            DepartamentoOficina = item.DepartamentoOficina,
                            Horarios = horarios,
                            Longitud = item.Longitud,
                            Latitud = item.Latitud,
                            ListaCartas = cartas
                        });




                    }
                }
            }
            catch (Exception ex)
            {

            }

            return sucursales;
        }

        public bool AgregaCartaMenu(CreateMenuDTO data, int IdSucursal)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    RelacionComercioCatalogo relacion = new RelacionComercioCatalogo();
                    relacion.IdComercio = IdSucursal;

                    context.RelacionComercioCatalogoes.Add(relacion);
                    context.SaveChanges();

                    FormatoCatalogo formato = new FormatoCatalogo();
                    formato.IdCatalogo = relacion.IdCatalogo;
                    formato.Nombre = data.nombre;
                    formato.Descripcion = data.descripcion;
                    formato.Imagen = data.imagen;
                    formato.FechaInicio = Equals(data.fechaInicio, "") ? DateTime.Now : DateTime.Parse(data.fechaInicio);
                    formato.FechaTermino = Equals(data.fechaFin, "") ? DateTime.Now : DateTime.Parse(data.fechaFin);
                    formato.HoraInicio = Equals(data.horaInicio, "") ? TimeSpan.Parse(DateTime.Now.ToString("HH:mm")) : TimeSpan.Parse(data.horaInicio);
                    formato.HoraTermino = Equals(data.horaFin, "") ? TimeSpan.Parse(DateTime.Now.ToString("HH:mm")) : TimeSpan.Parse(data.horaFin);
                    formato.Estatus = true;
                    formato.IdIdioma = "es";

                    context.FormatoCatalogoes.Add(formato);
                    context.SaveChanges();


                    for (int i = 0; i < 6; i++)
                    {
                        string translated = traslateAPI.TranslateText(String.Concat(data.nombre, "*", data.descripcion), objLanguages[i]);
                        string[] splitTranslated = translated.Split('*');

                        FormatoCatalogo formatoTranslated = new FormatoCatalogo();
                        formatoTranslated.IdCatalogo = relacion.IdCatalogo;
                        formatoTranslated.Nombre = String.IsNullOrEmpty(data.nombre) ? data.nombre : splitTranslated[0];
                        formatoTranslated.Descripcion = String.IsNullOrEmpty(data.descripcion) ? data.descripcion : splitTranslated[1];
                        formatoTranslated.Imagen = data.imagen;
                        formatoTranslated.FechaInicio = Equals(data.fechaInicio, "") ? DateTime.Now : DateTime.Parse(data.fechaInicio);
                        formatoTranslated.FechaTermino = Equals(data.fechaFin, "") ? DateTime.Now : DateTime.Parse(data.fechaFin);
                        formatoTranslated.HoraInicio = Equals(data.horaInicio, "") ? TimeSpan.Parse(DateTime.Now.ToString("HH:mm")) : TimeSpan.Parse(data.horaInicio);
                        formatoTranslated.HoraTermino = Equals(data.horaFin, "") ? TimeSpan.Parse(DateTime.Now.ToString("HH:mm")) : TimeSpan.Parse(data.horaFin);
                        formatoTranslated.Estatus = true;
                        formatoTranslated.IdIdioma = objLanguages[i];

                        context.FormatoCatalogoes.Add(formatoTranslated);
                        context.SaveChanges();

                    }
                }

            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool EliminaCartaMenu(int id)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    context.SPELIMINA_FORMATO_CATALOGO(id);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool EditaInformacionCartaMenu(CartaDTO data)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var idCatalogo = context.SPSELECCIONA_CARTA_MENU(data.idCarta).FirstOrDefault();

                    context.SPACTUALIZA_FORMATO_CATALOGO(data.idCarta, data.nombre, Convert.ToDateTime(data.fechaInicio), Convert.ToDateTime(data.fechaFin), TimeSpan.Parse(data.horaInicio), TimeSpan.Parse(data.horaFin),
                        data.descripcion, data.imagen, "es");

                    for (int i = 0; i < 6; i++)
                    {
                        string language = objLanguages[i];
                        string translated = traslateAPI.TranslateText(String.Concat(data.nombre, "*", data.descripcion), language);
                        string[] splitTranslated = translated.Split('*');
                        var formato = context.FormatoCatalogoes.Where(x => x.IdCatalogo == idCatalogo.IdCatalogo && x.IdIdioma == language).FirstOrDefault();

                        context.SPACTUALIZA_FORMATO_CATALOGO(formato.IdRegistro, String.IsNullOrEmpty(data.nombre) ? data.nombre : splitTranslated[0], Convert.ToDateTime(data.fechaInicio), Convert.ToDateTime(data.fechaFin), TimeSpan.Parse(data.horaInicio), TimeSpan.Parse(data.horaFin),
                        String.IsNullOrEmpty(data.descripcion) ? data.descripcion : splitTranslated[1], data.imagen, objLanguages[i]);

                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<CartaDTO> ListaCartaMenu(int IdSucursal, string language, int idCarta) 
        {
            List<CartaDTO> menu = new List<CartaDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    if (idCarta > 0)
                    {
                        CartaDTO cartaDTO = new CartaDTO();
                        cartaDTO = ListaCarta(idCarta, IdSucursal);

                        menu.Add(cartaDTO);
                    }
                    else
                    {
                        var result = context.RelacionComercioCatalogoes.Where(x => x.IdComercio == IdSucursal).ToList();

                        foreach (var item in result)
                        {

                            List<OfertasDTO> ofertas = new List<OfertasDTO>();
                            List<ListaSecciones> listas = new List<ListaSecciones>();


                            var carta = context.FormatoCatalogoes.Where(x => x.IdCatalogo == item.IdCatalogo && x.Estatus == true && x.IdIdioma == language).FirstOrDefault();

                            if (!Equals(carta, null))
                            {
                                var secc = context.SeccionesCatalogoes.Where(x => x.IdCatalogo == carta.IdRegistro && x.Ubicacion == 0 && x.IdIdioma == language).ToList();

                                var listaDescCualidades = context.SP_DESC_CUALIDADES_LANGUAGE(IdSucursal).ToList();
                                int indexSecc = 0;
                                foreach (var itemSecc in secc)
                                {

                                    List<SeccionesModel> secciones = new List<SeccionesModel>();
                                    ListaSecciones listaSecciones = new ListaSecciones();
                                    List<SeccionesModel> subSeccion = new List<SeccionesModel>();
                                    List<ProductosDTO> productos = new List<ProductosDTO>();
                                    var platos = context.ProductoPublicados.Where(x => x.IdItem == itemSecc.IdSeccion).ToList();
                                    var seccion = context.TipoSecciones.Where(x => x.IdSeccion == itemSecc.IdSeccion && x.IdIdioma == language).FirstOrDefault();
                                    var mensajeDt = context.MensajesCatalogoes.Where(x => x.IdSeccion == itemSecc.IdRegistro).FirstOrDefault();

                                    if (!Equals(seccion, null))
                                    {
                                        foreach (var itemPlatos in platos)
                                        {
                                            List<DescCualidadesDePlatos> cualidades = new List<DescCualidadesDePlatos>();

                                            var cualidad = new List<SP_DESC_CUALIDADES_LANGUAGE_Result>();

                                            if (language != "es")
                                            {
                                                var product = itemPlatos.Producto.IdCategoria;
                                                var productCualidad = context.Productos.Where(x => x.IdCategoria == product && x.IdIdioma == "es").FirstOrDefault();

                                                cualidad = listaDescCualidades.Where(x => x.IDProducto == productCualidad.IdProducto).ToList();

                                            }
                                            else
                                            {
                                                cualidad = listaDescCualidades.Where(x => x.IDProducto == itemPlatos.IdProducto).ToList();
                                            }

                                                
                                            foreach (var obj in cualidad)
                                            {
                                                cualidades.Add(new DescCualidadesDePlatos
                                                {
                                                    Id = obj.IdCualidad,
                                                    Nombre = obj.Nombre,
                                                    Desc = Equals(obj.Descripcion, "SI") || Equals(obj.Descripcion, "NO") ? "" : obj.Descripcion,
                                                    Valor = obj.Valor
                                                });
                                            }

                                            string image = "";

                                            if(language != "es")
                                            {
                                                var product = itemPlatos.Producto.IdCategoria;
                                                var productImage = context.Productos.Where(x => x.IdCategoria == product && x.IdIdioma == "es").FirstOrDefault();

                                                image = rutaImagenes + Regex.Replace(productImage.IdProducto.ToString(), @"\s+", "") + ".jpeg";
                                            }
                                            else
                                            {
                                                image = rutaImagenes + Regex.Replace(itemPlatos.Producto.IdProducto.ToString(), @"\s+", "") + ".jpeg";
                                            }


                                            if (!checkImage(image))
                                            {
                                                image = "https://commercial.bunn.com/img/image-not-available.png";
                                            }

                                            productos.Add(new ProductosDTO
                                            {
                                                IdPlato = itemPlatos.IdRegistro,
                                                IDComercio = itemPlatos.IdProducto,
                                                Nombre = itemPlatos.Producto.Nombre,
                                                Foto = image,
                                                Descripcion = itemPlatos.Producto.Descripcion,
                                                NombredeFantasiaInterno = itemPlatos.Producto.NombredeFantasiaInterno,
                                                Orden = itemPlatos.IdRegistro,
                                                Precio = itemPlatos.PrecioNormal,
                                                Checked = false,
                                                TieneOferta = false,
                                                descCualidades = cualidades,
                                                ControlaInventario = itemPlatos.Producto.ControlaInventario
                                            });


                                        }

                                        secciones.Add(new SeccionesModel
                                        {
                                            Pos = seccion.IdSeccion,
                                            Edit = false,
                                            IdSeccion = seccion.IdSeccion,
                                            NombreSeccion = seccion.Nombre,
                                            ColorSeccion = "",
                                            Platos = productos,
                                            IconOn = Equals(seccion.IconoOn, null) ? "" : seccion.IconoOn,
                                            TipoItem = (int)seccion.TipoItem,
                                            TipoSeccion = Equals(itemSecc.Ubicacion, 0) ? 1 : 2
                                        });


                                        var subSecciones = context.SeccionesCatalogoes.Where(x => x.Ubicacion == seccion.IdSeccion).ToList();

                                        foreach (var itemSub in subSecciones)
                                        {
                                            List<ProductosDTO> productosSub = new List<ProductosDTO>();
                                            var platosSub = context.ProductoPublicados.Where(x => x.IdItem == itemSub.IdSeccion).ToList();
                                            var seccionSub = context.TipoSecciones.Where(x => x.IdSeccion == itemSub.IdSeccion).FirstOrDefault();

                                            foreach (var itemPlatos in platosSub)
                                            {
                                                List<CualidadesDePlatos> cualidades = new List<CualidadesDePlatos>();
                                                var cualidad = context.CualidadesFuncionales.Where(x => x.IDProducto == itemPlatos.IdProducto).ToList();
                                                foreach (var obj in cualidad)
                                                {
                                                    cualidades.Add(new CualidadesDePlatos
                                                    {
                                                        Id = obj.IdRegistro,
                                                        IdTipoCualidad = obj.IDCualidad,
                                                        IdCualidad = obj.IDUnidaddeMedida,
                                                        Valor = obj.Valor
                                                    });
                                                }



                                                string image = rutaImagenes + itemPlatos.IdProducto + ".jpeg";

                                                if (!checkImage(image))
                                                {
                                                    image = "https://commercial.bunn.com/img/image-not-available.png";
                                                }

                                                productosSub.Add(new ProductosDTO
                                                {
                                                    IdPlato = itemPlatos.IdRegistro,
                                                    IDComercio = itemPlatos.IdProducto,
                                                    Nombre = itemPlatos.Producto.Nombre,
                                                    Foto = image,
                                                    Descripcion = itemPlatos.Producto.Descripcion,
                                                    NombredeFantasiaInterno = itemPlatos.Producto.NombredeFantasiaInterno,
                                                    Orden = itemPlatos.IdRegistro,
                                                    Precio = itemPlatos.PrecioNormal,
                                                    cualidades = cualidades,
                                                    Checked = false,
                                                });

                                            }

                                            secciones.Add(new SeccionesModel
                                            {
                                                Pos = seccionSub.IdSeccion,
                                                Edit = false,
                                                IdSeccion = seccionSub.IdSeccion,
                                                NombreSeccion = seccionSub.Nombre,
                                                ColorSeccion = "",
                                                Platos = productosSub,
                                                IconOn = Equals(seccionSub.IconoOn, null) ? "" : seccionSub.IconoOn,
                                                TipoItem = (int)seccionSub.TipoItem,
                                                TipoSeccion = 2
                                            });
                                        }


                                        listaSecciones.numSecc = indexSecc;
                                        listaSecciones.Secciones = secciones;

                                        indexSecc = indexSecc + 1;

                                        if (seccion.Nombre == "Ofertas")
                                        {
                                            var itemOferta = context.ItemOfertas.Where(x => x.IdProductoPublicado == seccion.IdSeccion).ToList();
                                            foreach (var itemOf in itemOferta)
                                            {
                                                List<ProductoDTO> productosObj = new List<ProductoDTO>();
                                                var ofertaDt = context.Ofertas.Where(x => x.IdOferta == itemOf.IdOferta).FirstOrDefault();
                                                var productosDt = context.ProductoOfertas.Where(x => x.IdOferta == itemOf.IdOferta).ToList();

                                                foreach (var itemPro in productosDt)
                                                {
                                                    productosObj.Add(new ProductoDTO
                                                    {
                                                        IdPlato = itemPro.IdRegistro,
                                                        IDComercio = itemPro.IdProductoPublicado,
                                                        Nombre = itemPro.Producto.Nombre,
                                                        Foto = itemPro.Producto.FotoPrincipalAlta,
                                                        Descripcion = itemPro.Producto.Descripcion,
                                                        NombredeFantasiaInterno = itemPro.Producto.NombredeFantasiaInterno,
                                                        Orden = itemPro.IdRegistro,
                                                        Precio = itemPro.PrecioOferta,
                                                        Checked = false,
                                                    });

                                                }

                                                ofertas.Add(new OfertasDTO
                                                {
                                                    Id = ofertaDt.IdOferta,
                                                    NombrePromocion = ofertaDt.NombreOferta,
                                                    TipoOferta = ofertaDt.TipoOferta,
                                                    DescuentoOferta = ofertaDt.Descuento,
                                                    FechadeInicio = Equals(ofertaDt.FechadeInicio, null) ? "" : ofertaDt.FechadeInicio.ToString(),
                                                    FechadeTermino = Equals(ofertaDt.FechadeTermino, null) ? "" : ofertaDt.FechadeTermino.ToString(),
                                                    HoraInicio = ofertaDt.HoraInicio.ToString(),
                                                    HoraFin = ofertaDt.HoraTermino.ToString(),
                                                    TipoPeriodicidad = ofertaDt.TipoPeriodicidad,
                                                    Periodicidad = ofertaDt.Periodicidad,
                                                    Platos = productosObj
                                                });
                                            }
                                        }

                                        listas.Add(listaSecciones);
                                    }



                                }

                                menu.Add(new CartaDTO
                                {
                                    idCarta = carta.IdRegistro,
                                    nombre = carta.Nombre,
                                    descripcion = carta.Descripcion,
                                    imagen = carta.Imagen,
                                    fechaInicio = carta.FechaInicio.ToString("yyyy-MM-dd"),
                                    fechaFin = carta.FechaTermino.ToString("yyyy-MM-dd"),
                                    horaInicio = carta.HoraInicio.ToString(),
                                    horaFin = carta.HoraTermino.ToString(),
                                    secciones = listas,
                                    Ofertas = ofertas
                                });
                            }
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {

            }
              return menu;
        }

        public bool checkImage(string url)
        {
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(url);
            request.Method = "HEAD";

            bool exists;
            try
            {
                request.GetResponse();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<CartaDTO> ListaCartaMenuCliente(int IdSucursal, int idCarta)
        {
            List<CartaDTO> menu = new List<CartaDTO>();

            try
            {
                if(idCarta > 0)
                {
                    CartaDTO cartaDTO = new CartaDTO();
                    cartaDTO = ListaCarta(idCarta, IdSucursal);

                    menu.Add(cartaDTO);
                }
                else
                {
                    using (BravumEntities context = new BravumEntities())
                    {
                        var result = new List<RelacionComercioCatalogo>();

                        result = context.RelacionComercioCatalogoes
                         .Where(x => x.IdComercio == IdSucursal).ToList();

                        foreach (var item in result)
                        {
                            List<SeccionesModel> secciones = new List<SeccionesModel>();
                            List<OfertasDTO> ofertas = new List<OfertasDTO>();

                            var carta = context.FormatoCatalogoes.Where(x => x.IdCatalogo == item.IdCatalogo && x.Estatus == true).FirstOrDefault();

                            if (!Equals(carta, null))
                            {

                                menu.Add(new CartaDTO
                                {
                                    idCarta = carta.IdRegistro,
                                    nombre = carta.Nombre,
                                    descripcion = carta.Descripcion,
                                    imagen = carta.Imagen,
                                    fechaInicio = carta.FechaInicio.ToString("yyyy-MM-dd"),
                                    fechaFin = carta.FechaTermino.ToString("yyyy-MM-dd"),
                                    horaInicio = carta.HoraInicio.ToString(),
                                    horaFin = carta.HoraTermino.ToString(),
                                    Ofertas = ofertas
                                });
                            }
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {

            }
            return menu;
        }

        public CartaDTO ListaCarta(int idCarta, int idSucursal)
        {
            CartaDTO menu = new CartaDTO();
            List<ListaSecciones> listas = new List<ListaSecciones>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    List<OfertasDTO> ofertas = new List<OfertasDTO>();


                    var carta = context.FormatoCatalogoes.Where(x => x.IdRegistro == idCarta && x.Estatus == true).FirstOrDefault();

                    if (!Equals(carta, null))
                    {
                        var secc = context.SeccionesCatalogoes.Where(x => x.IdCatalogo == carta.IdRegistro && x.Ubicacion == 0 && x.IdIdioma == "es").ToList();
                        var listaDescCualidades = context.SP_DESC_CUALIDADES_LANGUAGE(idSucursal).ToList();
                        int indexSecc = 0;
                        foreach (var itemSecc in secc)
                        {
                            List<SeccionesModel> secciones = new List<SeccionesModel>();
                            ListaSecciones listaSecciones = new ListaSecciones();
                            List<ProductosDTO> productos = new List<ProductosDTO>();


                            var platos = context.ProductoPublicados.Where(x => x.IdItem == itemSecc.IdSeccion).ToList();
                            var seccion = context.TipoSecciones.Where(x => x.IdSeccion == itemSecc.IdSeccion && x.IdIdioma == "es").FirstOrDefault();
                            var mensajeDt = context.MensajesCatalogoes.Where(x => x.IdSeccion == itemSecc.IdRegistro).FirstOrDefault();

                            if (!Equals(seccion, null))
                            {
                                foreach (var itemPlatos in platos)
                                {
                                    List<DescCualidadesDePlatos> cualidades = new List<DescCualidadesDePlatos>();

                                    var cualidad = listaDescCualidades.Where(x => x.IDProducto == itemPlatos.IdProducto).ToList();
                                    foreach (var obj in cualidad)
                                    {
                                        cualidades.Add(new DescCualidadesDePlatos
                                        {
                                            Id = obj.IdCualidad,
                                            Nombre = obj.Nombre,
                                            Desc = Equals(obj.Descripcion, "SI") || Equals(obj.Descripcion, "NO") ? "" : obj.Descripcion,
                                            Valor = obj.Valor
                                        });
                                    }


                                    string image = rutaImagenes + itemPlatos.IdProducto + ".jpeg";

                                    if (!checkImage(image))
                                    {
                                        image = "https://commercial.bunn.com/img/image-not-available.png";
                                    }

                                    productos.Add(new ProductosDTO
                                    {
                                        IdPlato = itemPlatos.IdRegistro,
                                        IDComercio = itemPlatos.IdProducto,
                                        Nombre = itemPlatos.Producto.Nombre,
                                        Foto = image,
                                        Descripcion = itemPlatos.Producto.Descripcion,
                                        NombredeFantasiaInterno = itemPlatos.Producto.NombredeFantasiaInterno,
                                        Orden = itemPlatos.IdRegistro,
                                        Precio = itemPlatos.PrecioNormal,
                                        Checked = false,
                                        TieneOferta = false,
                                        descCualidades = cualidades,
                                        ControlaInventario = itemPlatos.Producto.ControlaInventario
                                    });


                                }

                                secciones.Add(new SeccionesModel
                                {
                                    Pos = seccion.IdSeccion,
                                    Edit = false,
                                    IdSeccion = seccion.IdSeccion,
                                    NombreSeccion = seccion.Nombre,
                                    ColorSeccion = "",
                                    Platos = productos,
                                    IconOn = Equals(seccion.IconoOn, null) ? "" : seccion.IconoOn,
                                    TipoItem = (int)seccion.TipoItem,
                                    TipoSeccion = Equals(itemSecc.Ubicacion, 0) ? 1 : 2
                                });


                                var subSecciones = context.SeccionesCatalogoes.Where(x => x.Ubicacion == seccion.IdSeccion && x.IdIdioma == "es").ToList();

                                foreach (var itemSub in subSecciones)
                                {
                                    List<ProductosDTO> productosSub = new List<ProductosDTO>();
                                    var platosSub = context.ProductoPublicados.Where(x => x.IdItem == itemSub.IdSeccion).ToList();
                                    var seccionSub = context.TipoSecciones.Where(x => x.IdSeccion == itemSub.IdSeccion).FirstOrDefault();

                                    foreach (var itemPlatos in platosSub)
                                    {
                                        List<CualidadesDePlatos> cualidades = new List<CualidadesDePlatos>();
                                        var cualidad = context.CualidadesFuncionales.Where(x => x.IDProducto == itemPlatos.IdProducto).ToList();
                                        foreach (var obj in cualidad)
                                        {
                                            cualidades.Add(new CualidadesDePlatos
                                            {
                                                Id = obj.IdRegistro,
                                                IdTipoCualidad = obj.IDCualidad,
                                                IdCualidad = obj.IDUnidaddeMedida,
                                                Valor = obj.Valor
                                            });
                                        }




                                        string image = rutaImagenes + itemPlatos.IdProducto + ".jpeg";

                                        if (!checkImage(image))
                                        {
                                            image = "https://commercial.bunn.com/img/image-not-available.png";
                                        }


                                        productosSub.Add(new ProductosDTO
                                        {
                                            IdPlato = itemPlatos.IdRegistro,
                                            IDComercio = itemPlatos.IdProducto,
                                            Nombre = itemPlatos.Producto.Nombre,
                                            Foto = image,
                                            Descripcion = itemPlatos.Producto.Descripcion,
                                            NombredeFantasiaInterno = itemPlatos.Producto.NombredeFantasiaInterno,
                                            Orden = itemPlatos.IdRegistro,
                                            Precio = itemPlatos.PrecioNormal,
                                            cualidades = cualidades,
                                            Checked = false,
                                        });

                                    }

                                    secciones.Add(new SeccionesModel
                                    {
                                        Pos = seccionSub.IdSeccion,
                                        Edit = false,
                                        IdSeccion = seccionSub.IdSeccion,
                                        NombreSeccion = seccionSub.Nombre,
                                        ColorSeccion = "",
                                        Platos = productosSub,
                                        IconOn = Equals(seccionSub.IconoOn, null) ? "" : seccionSub.IconoOn,
                                        TipoItem = (int)seccionSub.TipoItem,
                                        TipoSeccion = 2
                                    });
                                }


                                listaSecciones.numSecc = indexSecc;
                                listaSecciones.Secciones = secciones;

                                indexSecc = indexSecc + 1;

                                if (seccion.Nombre == "Ofertas")
                                {
                                    var itemOferta = context.ItemOfertas.Where(x => x.IdProductoPublicado == seccion.IdSeccion).ToList();
                                    foreach (var itemOf in itemOferta)
                                    {
                                        List<ProductoDTO> productosObj = new List<ProductoDTO>();
                                        var ofertaDt = context.Ofertas.Where(x => x.IdOferta == itemOf.IdOferta).FirstOrDefault();
                                        var productosDt = context.ProductoOfertas.Where(x => x.IdOferta == itemOf.IdOferta).ToList();

                                        foreach (var itemPro in productosDt)
                                        {
                                            productosObj.Add(new ProductoDTO
                                            {
                                                IdPlato = itemPro.IdRegistro,
                                                IDComercio = itemPro.IdProductoPublicado,
                                                Nombre = itemPro.Producto.Nombre,
                                                Foto = itemPro.Producto.FotoPrincipalAlta,
                                                Descripcion = itemPro.Producto.Descripcion,
                                                NombredeFantasiaInterno = itemPro.Producto.NombredeFantasiaInterno,
                                                Orden = itemPro.IdRegistro,
                                                Precio = itemPro.PrecioOferta,
                                                Checked = false,
                                            });

                                        }

                                        ofertas.Add(new OfertasDTO
                                        {
                                            Id = ofertaDt.IdOferta,
                                            NombrePromocion = ofertaDt.NombreOferta,
                                            TipoOferta = ofertaDt.TipoOferta,
                                            DescuentoOferta = ofertaDt.Descuento,
                                            FechadeInicio = Equals(ofertaDt.FechadeInicio, null) ? "" : ofertaDt.FechadeInicio.ToString(),
                                            FechadeTermino = Equals(ofertaDt.FechadeTermino, null) ? "" : ofertaDt.FechadeTermino.ToString(),
                                            HoraInicio = ofertaDt.HoraInicio.ToString(),
                                            HoraFin = ofertaDt.HoraTermino.ToString(),
                                            TipoPeriodicidad = ofertaDt.TipoPeriodicidad,
                                            Periodicidad = ofertaDt.Periodicidad,
                                            Platos = productosObj
                                        });
                                    }
                                }

                                listas.Add(listaSecciones);
                            }



                        }

                        
                    }

                    menu.idCarta = carta.IdRegistro;
                    menu.nombre = carta.Nombre;
                    menu.descripcion = carta.Descripcion;
                    menu.imagen = carta.Imagen;
                    menu.fechaInicio = carta.FechaInicio.ToString("yyyy-MM-dd");
                    menu.fechaFin = carta.FechaTermino.ToString("yyyy-MM-dd");
                    menu.horaInicio = carta.HoraInicio.ToString();
                    menu.horaFin = carta.HoraTermino.ToString();
                    menu.secciones = listas;
                    menu.Ofertas = ofertas;
                }
            }
            catch (Exception ex)
            {

            }
            return menu;
        }
        public CartaDTO EditarCartaMenu(CartaDTO data, int IdSucursal)
        {
            string error = string.Empty;
            try
            {

                using (BravumEntities context = new BravumEntities())
                {
                    List<int> idsSecciones = new List<int>();
                    int idOferta = 0;
                    int idSeccionPadre = 0;

                    var idCatalogo = context.SPSELECCIONA_CARTA_MENU(data.idCarta).FirstOrDefault();


                    FormatoCatalogo catalogoUpdate = new FormatoCatalogo();
                    catalogoUpdate.IdRegistro = data.idCarta;
                    catalogoUpdate.IdCatalogo = idCatalogo.IdCatalogo;
                    catalogoUpdate.IdPais = 0;
                    catalogoUpdate.Nombre = data.nombre;
                    catalogoUpdate.FechaInicio = Convert.ToDateTime(data.fechaInicio);
                    catalogoUpdate.FechaTermino = Convert.ToDateTime(data.fechaFin);
                    catalogoUpdate.Colores = 0;
                    catalogoUpdate.TipodeLetra = 0;
                    catalogoUpdate.EstadoenlaPlataforma = 0;
                    catalogoUpdate.TipodeCatalogo = 0;
                    catalogoUpdate.Diasx7 = false;
                    catalogoUpdate.HoraInicio = TimeSpan.Parse(data.horaInicio);
                    catalogoUpdate.HoraTermino = TimeSpan.Parse(data.horaFin);
                    catalogoUpdate.Descripcion = data.descripcion;
                    catalogoUpdate.Imagen = data.imagen;
                    catalogoUpdate.Estatus = true;
                    catalogoUpdate.IdIdioma = "es";

                    context.FormatoCatalogoes.Add(catalogoUpdate);
                    context.Entry(catalogoUpdate).State = System.Data.Entity.EntityState.Modified;


                    for (int i = 0; i < 6; i++)
                    {
                        if(i != 5)
                        {
                            string translated = traslateAPI.TranslateText(String.Concat(data.nombre, "*", data.descripcion), objLanguages[i]);
                            string[] splitTranslated = translated.Split('*');
                            string idioma = objLanguages[i];
                            var formato = context.FormatoCatalogoes
                                .Where(x => x.IdIdioma == idioma && x.IdCatalogo == idCatalogo.IdCatalogo)
                                .FirstOrDefault();
                            string desc = "";
                            if (splitTranslated.Length > 1)
                            {
                                desc = splitTranslated[1];
                            }
                            formato.Nombre = String.IsNullOrEmpty(data.nombre) ? data.nombre : splitTranslated[0];
                            formato.Descripcion = String.IsNullOrEmpty(data.descripcion) ? data.descripcion : desc;
                        }
                    }

                    context.SaveChanges();

                    var formatoCatalogos = context.FormatoCatalogoes.Where(x => x.IdCatalogo == idCatalogo.IdCatalogo).ToList();
                    List<int> listaIdFormato = new List<int>();

                    foreach(var item in formatoCatalogos)
                    {
                        listaIdFormato.Add(item.IdRegistro);
                    }

                    var lIds = context.SeccionesCatalogoes.Where(x => listaIdFormato.Contains(x.IdCatalogo));
                    foreach (var item in lIds)
                    {
                        var secc = context.TipoSecciones.Where(x => x.IdSeccion == item.IdSeccion).FirstOrDefault();
                        if (!Equals(secc, null))
                        {
                            if (secc.Nombre == "Ofertas")
                            {
                                context.SPELIMINA_OFERTA(secc.IdSeccion);
                            }
                        }

                        idsSecciones.Add(item.IdSeccion);
                    }

                    if (idsSecciones.Count > 0)
                    {
                        string strIds = String.Join(", ", idsSecciones.ToArray());
                        context.SPELIMINA_TIPO_SECCIONES_POR_IDCARTA(strIds);
                        context.SPELIMINA_MENSAJES_SECCIONES(strIds);
                        context.SPELIMINA_SECCIONES_CATALOGO(strIds);
                        context.SPELIMINA_PRODUCTOS_PUBLICADOS(strIds);
                    }

                    foreach(var sections in data.secciones)
                    {
                        int idSection = 0;
                        int[] idSectionTranslated = new int[100];

                        foreach (var secc in sections.Secciones)
                        {

                            TipoSeccione secciones = new TipoSeccione();
                            secciones.IdIdioma = "es";
                            secciones.TipoComercio = 1;
                            secciones.Nombre = secc.NombreSeccion;
                            secciones.Cuarentena = 0;
                            secciones.IconoOn = secc.IconOn;
                            secciones.IconoOff = "";
                            secciones.TipoItem = secc.TipoItem;
                            secciones.TipoSeccion = secc.TipoSeccion;
                            secciones.Estatus = true;


                            if(secc.TipoSeccion == 1)
                            {
                                secciones.Ubicacion = 0;
                            }
                            else
                            {
                                secciones.Ubicacion = idSection;
                            }

                            context.TipoSecciones.Add(secciones);
                            context.SaveChanges();


                            SeccionesCatalogo catalogo = new SeccionesCatalogo();
                            catalogo.IdCatalogo = data.idCarta;
                            catalogo.IdSeccion = secciones.IdSeccion;
                            catalogo.Ubicacion = Equals(secc.TipoSeccion, 1) ? 0 : idSection;
                            catalogo.IdIdioma = "es";

                            context.SeccionesCatalogoes.Add(catalogo);
                            context.SaveChanges();

                            if (secc.TipoSeccion == 1)
                            {
                                idSection = secciones.IdSeccion;
                            }

                            if (secc.NombreSeccion == "Ofertas")
                            {
                                idOferta = secciones.IdSeccion;
                            }
                            else
                            {
                                foreach (var plato in secc.Platos)
                                {

                                    ProductoPublicado producto = new ProductoPublicado();
                                    try
                                    {
                                        if (plato.Orden == 3)
                                        {
                                            ProductoDTO productoDTO = new ProductoDTO
                                            {
                                                IDComercio = plato.IDComercio,
                                                Nombre = plato.Nombre,
                                                Descripcion = plato.Nombre,
                                                NombredeFantasiaInterno = plato.Nombre,
                                                Foto = plato.Foto,
                                                Categorias = new CategoriasPlatoDTO(),
                                                Cualidades = new List<CualidadesDePlatos>(),
                                                ControlaInventario = 3,
                                                Orden = 3
                                            };

                                            var response = modelProduct.CreaPlatos(productoDTO);
                                            error = response.ToString();


                                            producto.IdProducto = int.Parse(response);
                                        }
                                        else
                                        {
                                            producto.IdProducto = plato.IDComercio;
                                        }

                                        producto.IdItem = secciones.IdSeccion;
                                        producto.IdCategoria = 0;
                                        producto.ConPrecio = 1;
                                        producto.PrecioNormal = plato.Precio;
                                        producto.CompartenDescripcion = 1;
                                        producto.Pack = 1;

                                        context.ProductoPublicados.Add(producto);
                                        context.SaveChanges();
                                    }
                                    catch(Exception ex)
                                    {
                                        data = new CartaDTO();
                                        data.descripcion = ex.ToString();
                                        data.nombre = error;
                                    }

                                    
                                }
                            }



                            #region Traduccion
                            for (int i = 0; i < 6; i++)
                            {

                                if(i != 5)
                                {
                                    var formatoCatalogo = context.FormatoCatalogoes.Where(x => x.IdRegistro == data.idCarta).FirstOrDefault();
                                    string idioma = objLanguages[i];
                                    var idFormatoCatalogo = context.FormatoCatalogoes.Where(x => x.IdCatalogo == formatoCatalogo.IdCatalogo && x.IdIdioma == idioma).FirstOrDefault();

                                    string translated = traslateAPI.TranslateText(String.Concat(secc.NombreSeccion), objLanguages[i]);
                                    string[] splitTranslated = translated.Split('*');

                                    TipoSeccione seccionesTransalated = new TipoSeccione();
                                    seccionesTransalated.IdIdioma = objLanguages[i];
                                    seccionesTransalated.TipoComercio = 1;
                                    seccionesTransalated.Nombre = splitTranslated[0];
                                    seccionesTransalated.Cuarentena = 0;
                                    seccionesTransalated.IconoOn = secc.IconOn;
                                    seccionesTransalated.IconoOff = "";
                                    seccionesTransalated.TipoItem = secc.TipoItem;
                                    seccionesTransalated.TipoSeccion = secc.TipoSeccion;
                                    seccionesTransalated.Estatus = true;


                                    if (secc.TipoSeccion == 1)
                                    {
                                        seccionesTransalated.Ubicacion = 0;
                                    }
                                    else
                                    {
                                        seccionesTransalated.Ubicacion = idSectionTranslated[i];
                                    }

                                    context.TipoSecciones.Add(seccionesTransalated);
                                    context.SaveChanges();


                                    SeccionesCatalogo catalogoTransalated = new SeccionesCatalogo();
                                    catalogoTransalated.IdCatalogo = idFormatoCatalogo.IdRegistro;
                                    catalogoTransalated.IdSeccion = seccionesTransalated.IdSeccion;
                                    catalogoTransalated.Ubicacion = Equals(secc.TipoSeccion, 1) ? 0 : idSectionTranslated[i];
                                    catalogoTransalated.IdIdioma = objLanguages[i];

                                    context.SeccionesCatalogoes.Add(catalogoTransalated);
                                    context.SaveChanges();

                                    if (secc.TipoSeccion == 1)
                                    {
                                        idSectionTranslated[i] = seccionesTransalated.IdSeccion;
                                    }

                                    if (secc.NombreSeccion == "Ofertas")
                                    {
                                        idOferta = seccionesTransalated.IdSeccion;
                                    }
                                    else
                                    {
                                        foreach (var plato in secc.Platos)
                                        {

                                            var dish = context.Productos.Where(x => x.IdProducto == plato.IDComercio).FirstOrDefault();
                                            int idCategoria = dish.IdCategoria;
                                            string language = objLanguages[i];
                                            var dishTranslated = context.Productos.Where(x => x.IdCategoria == idCategoria && x.IdIdioma == language && x.ControlaInventario != 3).FirstOrDefault();

                                            if (dishTranslated != null)
                                            {
                                                ProductoPublicado producto = new ProductoPublicado();
                                                producto.IdItem = seccionesTransalated.IdSeccion;
                                                producto.IdProducto = dishTranslated.IdProducto;
                                                producto.IdCategoria = 0;
                                                producto.ConPrecio = 1;
                                                producto.PrecioNormal = plato.Precio;
                                                producto.CompartenDescripcion = 1;
                                                producto.Pack = 1;

                                                context.ProductoPublicados.Add(producto);
                                                context.SaveChanges();
                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                    

                    //if (!Equals(data.Ofertas, null))
                    //{
                    //    foreach (var item in data.Ofertas)
                    //    {
                    //        Oferta oferta = new Oferta();
                    //        oferta.NombreOferta = item.NombrePromocion;
                    //        oferta.TipoOferta = item.TipoOferta;
                    //        oferta.Descuento = item.DescuentoOferta;
                    //        oferta.FechaPublicaciOn = DateTime.Now;

                    //        if (!Equals(item.FechadeInicio, ""))
                    //        {
                    //            oferta.FechadeInicio = Convert.ToDateTime(item.FechadeInicio);
                    //        }

                    //        if (!Equals(item.FechadeTermino, ""))
                    //        {
                    //            oferta.FechadeTermino = Convert.ToDateTime(item.FechadeInicio);
                    //        }

                    //        if (!Equals(item.HoraInicio, ""))
                    //        {
                    //            oferta.HoraInicio = TimeSpan.Parse(item.HoraInicio); ;
                    //        }

                    //        if (!Equals(item.HoraFin, ""))
                    //        {
                    //            oferta.HoraTermino = TimeSpan.Parse(item.HoraFin);
                    //        }


                    //        oferta.TipoPeriodicidad = item.TipoPeriodicidad;
                    //        oferta.Periodicidad = item.Periodicidad;

                    //        context.Ofertas.Add(oferta);
                    //        context.SaveChanges();

                    //        ItemOferta itemOferta = new ItemOferta();
                    //        itemOferta.IdOferta = oferta.IdOferta;
                    //        itemOferta.IdProductoPublicado = idOferta;
                    //        itemOferta.PrecioOferta = 0;
                    //        itemOferta.Descuento = 0;
                    //        itemOferta.FechaActivacion = DateTime.Now;
                    //        itemOferta.FechaDesactivacion = DateTime.Now;

                    //        context.ItemOfertas.Add(itemOferta);
                    //        context.SaveChanges();

                    //        foreach (var producto in item.Platos)
                    //        {
                    //            ProductoOferta productoOferta = new ProductoOferta();
                    //            productoOferta.IdOferta = oferta.IdOferta;
                    //            productoOferta.IdProductoPublicado = producto.IDComercio;
                    //            productoOferta.IdCategoria = 0;
                    //            productoOferta.PrecioOferta = producto.Precio;
                    //            productoOferta.Descuento = 0;

                    //            context.ProductoOfertas.Add(productoOferta);
                    //            context.SaveChanges();
                    //        }
                    //    }
                    //}
                    
                }
            }
            catch (Exception ex)
            {
                data = new CartaDTO();
                data.nombre = error;
                data.descripcion = ex.Message;
            }
            return data;
        }

        public bool AgregaOferta(OfertasDTO data)
        {
            try
            {

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<OfertasDTO> ListarOfertas()
        {
            List<OfertasDTO> oferta = new List<OfertasDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    //var data = context.CartaMenuOfertas.ToList();

                    //foreach(var item in data)
                    //{
                    //    oferta.Add(new OfertasDTO
                    //    {
                    //        Id = item.Id,
                    //        IdComercio = item.IDComercio,
                    //        NombrePromocion = item.NombrePromocion,
                    //        DetallePromocion = item.DetallePromocion,
                    //        TipoOferta = item.TipoOferta,
                    //        DescuentoOferta = item.DescuentoOferta,
                    //        FechadeInicio = item.FechadeInicio,
                    //        FechadeTermino = item.FechadeTermino,
                    //        HoraInicio = item.HoraInicio,
                    //        HoraFin = item.HoraFin,
                    //        TipoPeriodicidad = (int)item.TipoPeriodicidad,
                    //        TipoComercio = item.TipoComercio,
                    //        Periodicidad = item.Periodicidad
                    //    }) ;
                    //}
                }
            }
            catch (Exception)
            {
                oferta = new List<OfertasDTO>();
            }

            return oferta;
        }

        public List<CualidadesFuncionalesDTO> ListaCualidades()
        {
            List<CualidadesFuncionalesDTO> cualidades = new List<CualidadesFuncionalesDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var response = context.TipoCualidadesFuncionales.Where(x => x.Estatus == true).ToList();

                    foreach (var item in response)
                    {
                        cualidades.Add(new CualidadesFuncionalesDTO
                        {
                            Id = item.IdCualidad,
                            Nombre = item.Nombre,
                            IdTipoUnidadMedida = item.IdTipoUnidaddeMedida
                        });
                    }
                }
            }
            catch (Exception)
            {
                cualidades = new List<CualidadesFuncionalesDTO>();
            }


            return cualidades;
        }

        public List<UnidadesDeMedidaDTO> ListaUnidades()
        {
            List<UnidadesDeMedidaDTO> unidades = new List<UnidadesDeMedidaDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var response = context.UnidadeDeMedidas.ToList();

                    foreach (var item in response)
                    {
                        unidades.Add(new UnidadesDeMedidaDTO
                        {
                            Id = item.IdUnidad,
                            IdUnidad = (int)item.IdTipoUnidadMedia,
                            UnidadDeMedida = item.Descripcion,
                            Minimo = item.Minimo,
                            Maximo = item.Maximo,
                            TieneMaxMin = (bool)item.TieneMaxMin
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return unidades;
        }

        public sameQuality CreaCualidad(CualidadDTO data, int op)
        {
            sameQuality response = new sameQuality();
            try
            {

                using (BravumEntities context = new BravumEntities())
                {
                    //BUSCA SIMILAR
                    var same = context.SPBUSCA_SIMILARES_TIPOCUALIDADES(data.Nombre).FirstOrDefault();
                    if (!Equals(same, null) && op == 0)
                    {

                        response.result = false;
                        response.name = same.Nombre;
                    }
                    else
                    {
                        TipoCualidadesFuncionale tabla = new TipoCualidadesFuncionale();
                        tabla.TipodeComercio = 0;
                        tabla.IdCualidad = data.IdCualidad;
                        tabla.IdIdioma = "ES";
                        tabla.Nombre = data.Nombre;
                        tabla.IdTipoUnidaddeMedida = data.IdCualidad;
                        tabla.Buscable = 1;
                        tabla.Logo = "";
                        tabla.Id = data.IdCualidad;
                        tabla.Cuarentena = 1;
                        tabla.Estatus = true;

                        context.TipoCualidadesFuncionales.Add(tabla);
                        context.SaveChanges();


                        response.result = true;
                        response.name = "Cualidad agregada";
                    }

                    
                }
            }
            catch (Exception ex)
            {
                response.result = false;
                response.name = ex.Message;
            }

            return response;
        }

        public List<TabladeTablasDTO> ListadoTabladeTablas(int IdTabla)
        {
            List<TabladeTablasDTO> data = new List<TabladeTablasDTO>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var result = context.TabladeTablas.Where(x => x.IdTabla == IdTabla).ToList();

                    foreach (var item in result)
                    {
                        data.Add(new TabladeTablasDTO
                        {
                            Id = item.IdRegistro,
                            IdTabla = item.IdTabla,
                            Codigo = item.Codigo,
                            DescripcionCorta = item.DescripcionCorta
                        });
                    }
                }
            }
            catch (Exception)
            {
                data = new List<TabladeTablasDTO>();
            }

            return data;
        }

        public bool ValidaRut(string rut)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var result = context.ComercioSucursalesGrupoes.Where(x => x.NumeroVAT == rut).FirstOrDefault();

                    if (Equals(result, null))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public RestaurantCartaMenu restaurantesCarta()
        {
            RestaurantCartaMenu information = new RestaurantCartaMenu();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var restaurantesDbo = context.ComercioSucursalesGrupoes.Where(x => x.IdComercio == 3).FirstOrDefault();

                    List<CartaDTO> menu = new List<CartaDTO>();
                    //var idFormatoCarta = context.RelacionComercioCatalogoes.Where(x => x.IdComercio == restaurantesDbo.IdComercio).ToList();
                    List<int> idFormatoCarta = new List<int>();
                    idFormatoCarta.Add(6);
                    idFormatoCarta.Add(7);

                    foreach (var itemCarta in idFormatoCarta)
                    {
                        var carta = ListaCarta(itemCarta, 0);
                        menu.Add(carta);
                    }

                    information.IdComercio = restaurantesDbo.IdComercio;
                    information.NombreComercio = restaurantesDbo.NombreComercio;
                    information.Direccion = restaurantesDbo.MarcaComercial;
                    information.Imagen = restaurantesDbo.Logo;
                    information.Menus = menu;

                }
            }
            catch (Exception ex)
            {

            }

            return information;
        }

        public List<IconsDTO> GetIcons()
        {
            List<IconsDTO> icons = new List<IconsDTO>();
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var lIcons = context.Icons.Where(x => x.Estatus == true).ToList();

                    foreach (var item in lIcons)
                    {
                        icons.Add(new IconsDTO
                        {
                            id = item.Id,
                            name = item.Name,
                            code = item.Code
                        });
                    }

                    //var files = Directory.GetFiles(@"C:\Users\Efrain\Documents\Proyectos\Bravum\Repositorios\bravum\src\assets\Iconos\", "*.*", SearchOption.AllDirectories);

                    //foreach (var item in files)
                    //{
                    //    Icon icon = new Icon();
                    //    string name = Path.GetFileName(item);
                    //    string nname = name.Replace(".png", "");
                    //    icon.Name = name;
                    //    icon.Code = name;
                    //    icon.Estatus = true;

                    //    context.Icons.Add(icon);
                    //    context.SaveChanges();
                    //}
                }
            }
            catch (Exception ex)
            {

            }

            return icons;
        }

        public string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}
