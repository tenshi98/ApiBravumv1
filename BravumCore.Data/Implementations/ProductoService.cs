using BravumCore.Data.Interfaces;
using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using BravumCore.Model;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.ExtendedProperties;
using Google.Cloud.Translation.V2;
using GoogleTranslateFreeApi;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using static System.Net.Mime.MediaTypeNames;
using SubReceta = BravumCore.Entities.DTOs.SubReceta;

namespace BravumCore.Data.Implementations
{
    public class ProductoService : IProductosService
    {
        private string rutaRestaurante = ConfigurationManager.AppSettings["RutaRestaurant"].ToString();
        private string rutaCliente = ConfigurationManager.AppSettings["RutaCliente"].ToString();
        private string rutaImagenes = ConfigurationManager.AppSettings["urlProduct"].ToString();
        private static ProductoService instance;
        private string[] objLanguages = { "en", "fr", "it", "zh", "ar", "de" };
        private TraslateAPI traslateAPI = new TraslateAPI();
        private ProductoService()
        {
        }
        public static ProductoService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ProductoService();
                }
                return instance;
            }
        }
        public string CreaPlatos(ProductoDTO data)
        {
            try
            {
                using(BravumEntities context = new BravumEntities())
                {

                    string nombreFoto = RemoveSpecialCharacters(data.Nombre);
                    string IdProduct = "";

                    Categoria categorias = new Categoria();
                    categorias.IdComercio = data.IDComercio;
                    categorias.IdCat1 = data.Categorias.Cat1;
                    categorias.IdCat2 = data.Categorias.Cat2;
                    categorias.IdCat3 = data.Categorias.Cat3;
                    categorias.IdCat4 = data.Categorias.Cat4;
                    categorias.IdCat5 = data.Categorias.Cat5;

                    context.Categorias.Add(categorias);
                    context.SaveChanges();

                    Producto information = new Producto();
                    information.IdComercio = data.IDComercio;
                    information.IdCategoria = categorias.IdCategoria;
                    information.Nombre = data.Nombre;
                    information.Descripcion = data.Descripcion;
                    information.NombredeFantasiaInterno = data.NombredeFantasiaInterno;
                    information.IdIdioma = "es";
                    information.FotoPrincipalAlta = String.Concat(Regex.Replace(nombreFoto, @"\s+", ""), ".jpeg");
                    information.Estatus = true;
                    information.ControlaInventario = data.ControlaInventario;

                    context.Productos.Add(information);
                    context.SaveChanges();

                    IdProduct = information.IdProducto.ToString();

                    if (data.Orden != 3)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            string nameTranslated = traslateAPI.TranslateText(String.Concat(data.Nombre), objLanguages[i]);
                            string fantacyTranslated = traslateAPI.TranslateText(String.Concat(data.NombredeFantasiaInterno), objLanguages[i]);
                            string descTranslated = traslateAPI.TranslateText(String.Concat(data.Descripcion), objLanguages[i]);

                            Producto product = new Producto();
                            product.IdComercio = data.IDComercio;
                            product.IdCategoria = categorias.IdCategoria;
                            product.Nombre = nameTranslated;
                            product.Descripcion = descTranslated;
                            product.NombredeFantasiaInterno = string.IsNullOrEmpty(data.NombredeFantasiaInterno) ? data.NombredeFantasiaInterno : fantacyTranslated;
                            product.IdIdioma = objLanguages[i]; ;
                            product.FotoPrincipalAlta = String.Concat(Regex.Replace(nombreFoto, @"\s+", ""), ".jpeg");
                            product.Estatus = true;

                            context.Productos.Add(product);
                            context.SaveChanges();

                        }
                    }

                    if (!string.IsNullOrEmpty(data.Foto))
                    {
                        try
                        {
                            Base64ToImage(data.Foto, String.Concat(rutaRestaurante, information.IdProducto, ".jpeg"));
                        }
                        catch (Exception ex)
                        {
                            return ex.Message;
                        }
                    }

                    foreach (var item in data.Cualidades)
                    {
                        CualidadesFuncionale cualidad = new CualidadesFuncionale();
                        cualidad.IDProducto = information.IdProducto;
                        cualidad.IDUnidaddeMedida = item.IdCualidad;
                        cualidad.IDCualidad = item.IdTipoCualidad;
                        cualidad.Valor = Convert.ToString(item.Valor);
                        cualidad.Estatus = true;

                        context.CualidadesFuncionales.Add(cualidad);
                        context.SaveChanges();
                    }

                    switch (data.Orden)
                    {
                        case 3:
                            return IdProduct;
                        default:
                            return "true";
                    }
                }
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }

        public bool EditarPlatos(ProductoDTO data, int idRestaurant)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {


                    string nombreFoto = RemoveSpecialCharacters(data.Nombre);

                    context.SPELIMINA_CUALIDADES_POR_PLATO(data.IDComercio);
                    int idCat = (int)context.SPSELECIONA_ID_CATEGORIA(data.IDComercio).FirstOrDefault();

                    Categoria categorias = new Categoria();
                    categorias.IdCategoria = idCat;
                    categorias.IdComercio = idRestaurant;
                    categorias.IdCat1 = data.Categorias.Cat1;
                    categorias.IdCat2 = data.Categorias.Cat2;
                    categorias.IdCat3 = data.Categorias.Cat3;
                    categorias.IdCat4 = data.Categorias.Cat4;
                    categorias.IdCat5 = data.Categorias.Cat5;

                    context.Categorias.Add(categorias);
                    context.Entry(categorias).State = System.Data.Entity.EntityState.Modified;
                    context.SaveChanges();

                    Producto information = new Producto();
                    information.IdProducto = data.IDComercio;
                    information.IdCategoria = idCat;
                    information.Nombre = data.Nombre;
                    information.Descripcion = data.Descripcion;
                    information.NombredeFantasiaInterno = data.NombredeFantasiaInterno;
                    information.IdIdioma = "es";
                    information.IdComercio = idRestaurant;
                    information.FotoPrincipalAlta = String.Concat(Regex.Replace(nombreFoto, @"\s+", ""), ".jpeg");
                    information.Estatus = true;

                    context.Productos.Add(information);
                    context.Entry(information).State = System.Data.Entity.EntityState.Modified;
                    context.SaveChanges();

                    for (int i = 0; i < 6; i++)
                    {
                        string nameTranslated = traslateAPI.TranslateText(String.Concat(data.Nombre), objLanguages[i]);
                        string fantacyTranslated = traslateAPI.TranslateText(String.Concat(data.NombredeFantasiaInterno), objLanguages[i]);
                        string descTranslated = traslateAPI.TranslateText(String.Concat(data.Descripcion), objLanguages[i]);
                        var idIdioma = objLanguages[i];

                        var productToUpdate = context.Productos.Where(x => x.IdCategoria == idCat && x.IdIdioma == idIdioma).FirstOrDefault();

                        using (BravumEntities contextDishes = new BravumEntities())
                        {
                            Producto product = new Producto();
                            product.IdProducto = productToUpdate.IdProducto;
                            product.IdComercio = idRestaurant;
                            product.IdCategoria = idCat;
                            product.Nombre = nameTranslated;
                            product.Descripcion = descTranslated;
                            product.NombredeFantasiaInterno = string.IsNullOrEmpty(data.NombredeFantasiaInterno) ? data.NombredeFantasiaInterno : fantacyTranslated;
                            product.IdIdioma = idIdioma;
                            product.FotoPrincipalAlta = String.Concat(Regex.Replace(nombreFoto, @"\s+", ""), ".jpeg");
                            product.Estatus = true;

                            contextDishes.Productos.Add(product);
                            contextDishes.Entry(product).State = System.Data.Entity.EntityState.Modified;
                            contextDishes.SaveChanges();
                        }
                            

                    }


                    


                    if (data.Foto.Contains("data:image/"))
                    {
                        Base64ToImage(data.Foto, String.Concat(rutaRestaurante, information.IdProducto, ".jpeg"));
                    }

                    foreach (var item in data.Cualidades)
                    {
                        CualidadesFuncionale cualidad = new CualidadesFuncionale();
                        cualidad.IDProducto = information.IdProducto;
                        cualidad.IDUnidaddeMedida = item.IdCualidad;
                        cualidad.IDCualidad = item.IdTipoCualidad;
                        cualidad.Valor = Convert.ToString(item.Valor);
                        cualidad.Estatus = true;

                        context.CualidadesFuncionales.Add(cualidad);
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

        public bool AsignarCualidadesFuncionales(CualidadesGenerales data)
        {
            using (BravumEntities context = new BravumEntities())
            {


                try
                {
                    List<string> ids = data.Cualidades.Select(obj => obj.id.ToString()).ToList();
                    string cualidades = string.Join(", ", ids);

                    foreach(var item in data.Productos)
                    {
                        context.SPELIMINA_CUALIDADES_POR_PLATO_GENERALES(item.ToString(), cualidades);
                    }

                    foreach (var item in data.Productos)
                    {
                        foreach (var cualidadGeneral in data.Cualidades)
                        {
                            if(cualidadGeneral.valor != "0")
                            {

                                CualidadesFuncionale cualidad = new CualidadesFuncionale();
                                cualidad.IDProducto = item;
                                cualidad.IDUnidaddeMedida = 45;
                                cualidad.IDCualidad = cualidadGeneral.id;
                                cualidad.Valor = Convert.ToString(cualidadGeneral.valor);
                                cualidad.Estatus = true;

                                context.CualidadesFuncionales.Add(cualidad);
                                context.SaveChanges();
                            }
                        }
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            
        }
        public bool EditaPlatoCarta(ProductoDTO data)
        {
            try
            {
                using (BravumEntities context = new BravumEntities()) 
                {
                    context.SPEDITA_INFO_PRODUCTO(data.IDComercio, data.Nombre, data.Descripcion);
                    var idCategory = context.Productos.Where(x => x.IdProducto == data.IDComercio && x.IdIdioma == "es").FirstOrDefault();
                    

                    for(int i = 0; i < 6; i++)
                    {
                        string idioma = objLanguages[i];
                        var product = context.Productos.Where(x => x.IdCategoria == idCategory.IdCategoria && x.IdIdioma == idioma).FirstOrDefault();
                        string nameTranslated = traslateAPI.TranslateText(String.Concat(data.Nombre), idioma);
                        string descTranslated = traslateAPI.TranslateText(String.Concat(data.Descripcion), idioma);

                        context.SPEDITA_INFO_PRODUCTO(product.IdProducto, nameTranslated, descTranslated);
                    }
                    
                    if(data.Foto.Contains("data:image/"))
                    {
                        Base64ToImage(data.Foto, String.Concat(rutaRestaurante, data.IDComercio, ".jpeg"));
                    }
                }
                
                return true;
            }catch(Exception ex)
            {
                return false;
            }
        }
        public bool EliminaPlatos(int IdPlato)
        {
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    context.SPELIMINA_PLATO(IdPlato);
                }
                return true;
            }catch(Exception ex)
            {
                return false;
            }
        }

        public void Base64ToImage(string base64String, string ruta)
        {

            string foto = base64String;
            string convert = string.Empty;

            var data = foto.Substring(11, 10);

            switch (data)
            {
                case "png;base64":
                    convert = foto.Replace("data:image/png;base64,", String.Empty);
                    writePhoto(convert, ruta);
                    break;
                case "jpeg;base6":
                    convert = foto.Replace("data:image/jpeg;base64,", String.Empty);
                    writePhoto(convert, ruta);
                    break;
                case "jpg;base64":
                    convert = foto.Replace("data:image/jpg;base64,/", String.Empty);
                    writePhoto(convert, ruta);
                    break;
                default:
                    writePhoto(convert, ruta);
                    break;
            }





            
        }

        public void writePhoto(string convert, string ruta)
        {
            var bytes = Convert.FromBase64String(convert);

            using (var imageFile = new FileStream(ruta, FileMode.Create))
            {
                imageFile.Write(bytes, 0, bytes.Length);
                imageFile.Flush();
            }
        }

        public List<ProductoDTO> BuscaProductos(int id, string palabra)
        {
            List<ProductoDTO> platos = new List<ProductoDTO>();
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    var result = context.Productos.Where(x => x.Estatus == true && x.IdComercio == id && x.IdIdioma == "es" && x.ControlaInventario != 3).ToList();
                    foreach (var item in result)
                    {
                        List<CualidadesDePlatos> cualidades = new List<CualidadesDePlatos>();
                        CategoriasPlatoDTO cat = new CategoriasPlatoDTO();

                        var categoria = context.Categorias.Where(x => x.IdCategoria == item.IdCategoria).FirstOrDefault();
                        cat.Cat1 = (int)categoria.IdCat1;
                        cat.Cat2 = (int)categoria.IdCat2;
                        cat.Cat3 = (int)categoria.IdCat3;
                        cat.Cat4 = (int)categoria.IdCat4;
                        cat.Cat5 = (int)categoria.IdCat5;

                        var cualidad = context.CualidadesFuncionales.Where(x => x.IDProducto == item.IdProducto).ToList();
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

                        string nombreImagen = RemoveSpecialCharacters(item.Nombre);
                        platos.Add(new ProductoDTO
                        {
                            IDComercio = item.IdProducto,
                            Nombre = item.Nombre,
                            Descripcion = item.Descripcion,
                            NombredeFantasiaInterno = item.NombredeFantasiaInterno,
                            Categorias = cat,
                            Cualidades = cualidades,
                            Foto = rutaImagenes + item.IdProducto + ".jpeg"
                        });

                    }
                }
            }catch(Exception ex)
            {
                platos = new List<ProductoDTO>();
            }

            return platos.OrderBy(x => x.Nombre).ToList();
        }   

        public List<ProductoDTO> ListaProductos()
        {
            List<ProductoDTO> products = new List<ProductoDTO>();

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    var result = context.Productos.Where(x => x.Estatus == true && x.ControlaInventario != 3).ToList();
                    foreach (var item in result)
                    {
                        List<CualidadesDePlatos> cualidades = new List<CualidadesDePlatos>();
                        CategoriasPlatoDTO cat = new CategoriasPlatoDTO();
                        
                        var categoria = context.Categorias.Where(x => x.IdCategoria == item.IdCategoria).FirstOrDefault();
                        cat.Cat1 = (int)categoria.IdCat1;
                        cat.Cat2 = (int)categoria.IdCat2;
                        cat.Cat3 = (int)categoria.IdCat3;
                        cat.Cat4 = (int)categoria.IdCat4;
                        cat.Cat5 = (int)categoria.IdCat5;

                        var cualidad = context.CualidadesFuncionales.Where(x => x.IDProducto == item.IdProducto).ToList();
                        foreach(var obj in cualidad)
                        {
                            cualidades.Add(new CualidadesDePlatos
                            {
                                Id = obj.IdRegistro,
                                IdTipoCualidad = obj.IDUnidaddeMedida,
                                IdCualidad = obj.IDCualidad,
                                Valor = obj.Valor
                            });
                        }


                        string nombreImagen = RemoveSpecialCharacters(item.Nombre);

                        products.Add(new ProductoDTO
                        {
                            IDComercio = item.IdProducto,
                            Nombre = item.Nombre,
                            Descripcion = item.Descripcion,
                            NombredeFantasiaInterno = item.NombredeFantasiaInterno,
                            Categorias = cat,
                            Cualidades = cualidades,
                            Foto = rutaImagenes + item.IdProducto + ".jpeg"
                        });
                    }
                }
            }catch(Exception ex)
            {

            }
            return products;
        }

        public bool AgregaIngredientes(IngredientesDTO data)
        {
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                //    Ingrediente info = new Ingrediente();
                //    info.IDClasificación = data.IDClasificación;
                //    info.IDSubClasificación = data.IDSubClasificación;
                //    info.IDIdioma = data.IDIdioma;
                //    info.Nombre = data.Nombre;
                //    info.IDTipoUnidaddeMedida = data.IDTipoUnidaddeMedida;
                //    info.IDComercio = data.IDComercio;
                //    info.Cuarentena = data.Cuarentena;

                //    context.Ingredientes.Add(info);
                //    context.SaveChanges();
                }
                return true;
            }catch(Exception ex)
            {
                return false;
            }
        }

        public List<IngredientesModel> ListaIngredientes(int IdClasificacion)
        {
            List<IngredientesModel> data = new List<IngredientesModel>();
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //List<ClasificacionIngrediente> result = new List<ClasificacionIngrediente>();
                    
                    //if(IdClasificacion == 0)
                    //{
                    //    result = context.ClasificacionIngredientes.ToList();
                    //}
                    //else
                    //{
                    //    result = context.ClasificacionIngredientes.Where(x => x.IdClasificacion == IdClasificacion).ToList();
                    //}
                    //foreach(var item in result)
                    //{
                    //    List<IngredientesDTO> lista = new List<IngredientesDTO>();
                    //    var dataIngredientes = item.Ingredientes.ToList();

                    //    foreach(var ingrediente in dataIngredientes)
                    //    {
                    //        lista.Add(new IngredientesDTO
                    //        {
                    //            IDClasificación = ingrediente.IDClasificación,
                    //            IDIngrediente = ingrediente.IDIngrediente,
                    //            IDSubClasificación = ingrediente.IDSubClasificación,
                    //            IDIdioma = ingrediente.IDIdioma,
                    //            Nombre = ingrediente.Nombre,
                    //            IDTipoUnidaddeMedida = ingrediente.IDTipoUnidaddeMedida,
                    //            Cuarentena = ingrediente.Cuarentena
                    //        });
                    //    }

                    //    data.Add(new IngredientesModel
                    //    {
                    //        IdClasificacion = item.IdClasificacion,
                    //        Nombre = item.Nombre,
                    //        ingredientes = lista
                    //    });
                    //}

                    return data;
                }
            }catch(Exception ex)
            {
                return data;
            }
        }

        public bool CreaModificador(Modificadores data)
        {
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //int tipo = Equals(data.SeleccionMultiple, true) ? 1 : 2;

                    //Opcione opcione = new Opcione();
                    //opcione.IDComercio = 1;
                    //opcione.NombreaMostrar = data.Nombre;
                    //opcione.TipoOpción = tipo;
                    //opcione.CantidadMáxima = data.Maximo;
                    //opcione.CantidadMínima = data.Minimo;

                    //context.Opciones.Add(opcione);
                    //context.SaveChanges();

                    //foreach (var item in data.Elementos)
                    //{
                    //    int tipoPrecio = Equals(item.Precio, true) ? 1 : 2;
                    //    ProductoOpcione producto = new ProductoOpcione();
                    //    producto.IDOpción = opcione.IdOpcion;
                    //    producto.IDProducto = 1;
                    //    producto.CantidadMáxima = item.Maximo;
                    //    producto.CantidadMínima = item.Minimo;
                    //    producto.TipoPrecio = tipoPrecio;
                    //    producto.Precio = item.Costo;
                    //    producto.NombreaMostrar = item.Nombre;
                    //    producto.Ubicación = 1;

                    //    context.ProductoOpciones.Add(producto);
                    //    context.SaveChanges();
                    //}

                    
                }
            }catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        public List<Modificadores> ListaModificadores(int IdSucursal)
        {
            List<Modificadores> modificadores = new List<Modificadores>();
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //var response = context.Opciones.ToList();

                    //foreach(var item in response)
                    //{
                    //    List< ElementosModificadores> productosOpciones = new List<ElementosModificadores>();
                    //    var productos = context.ProductoOpciones.Where(x => x.IDOpción == item.IdOpcion).ToList();

                    //    foreach(var pro in productos)
                    //    {
                    //        productosOpciones.Add(new ElementosModificadores
                    //        {
                    //            IdElemento = pro.Id,
                    //            Nombre = pro.NombreaMostrar,
                    //            Precio = true,
                    //            ValorAdicional = false,
                    //            Costo = pro.Precio,
                    //            Maximo = pro.CantidadMáxima,
                    //            Minimo = pro.CantidadMínima,
                    //            Estatus = true
                    //        });
                    //    }

                    //    modificadores.Add(new Modificadores
                    //    {
                    //        IdModificador = item.IdOpcion,
                    //        Nombre = item.NombreaMostrar,
                    //        SeleccionMultiple = true,
                    //        SeleccionUnica = false,
                    //        Maximo = item.CantidadMáxima,
                    //        Minimo = item.CantidadMínima,
                    //        Precio = 1200,
                    //        Elementos = productosOpciones
                    //    });
                    //}
                }
            }catch(Exception ex)
            {

            }
            return modificadores;
        }

        public List<IngredienteMaestro> ListaIngredientesMaestro()
        {
            List<IngredienteMaestro> ingredientes = new List<IngredienteMaestro>();

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //var response = context.IngredientesMaestroes.ToList();

                    //foreach(var item in response)
                    //{
                    //    ingredientes.Add(new IngredienteMaestro
                    //    {
                    //        Id = item.IDIngrediente,
                    //        Nombre = item.Nombre
                    //    });
                    //}
                }
            }catch(Exception ex)
            {
                ingredientes = new List<IngredienteMaestro>();
            }

            return ingredientes;
        }

        public bool CrearSubReceta(SubReceta data)
        {
            bool response = true;

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //Model.SubReceta subReceta = new Model.SubReceta();
                    //subReceta.IdComercio = data.IdComercio;
                    //subReceta.Nombre = data.Nombre;
                    //subReceta.Cantidad = data.Cantidad;
                    //subReceta.IDUnidaddeMedida = data.IdUnidaddeMedida;

                    //context.SubRecetas.Add(subReceta);
                    //context.SaveChanges();

                    //foreach(var item in data.Detalles)
                    //{
                    //    Model.SubRecetaDetalle detalle = new Model.SubRecetaDetalle();
                    //    detalle.IdSubReceta = subReceta.IDSubReceta;
                    //    detalle.IdIngrediente = item.IdIngrediente;
                    //    detalle.Cantidad = item.Cantidad;
                    //    detalle.IdUnidadDeMedida = item.IdUnidaddeMedida;
                    //    detalle.CoeficienteMerma = item.CoeficienteMerma;

                    //    context.SubRecetaDetalles.Add(detalle);
                    //    context.SaveChanges();
                    //}
                }
            }
            catch (Exception)
            {
                response = false;
            }

            return response;
        }

        public List<SubReceta> ListaSubReceta()
        {
            List<SubReceta> subRecetas = new List<SubReceta>();

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //var respose = context.SubRecetas.ToList();

                    //foreach(var subrecta in respose)
                    //{
                    //    List< Entities.DTOs.SubRecetaDetalle> detalle = new List<Entities.DTOs.SubRecetaDetalle>();
                    //    var detalles = context.SubRecetaDetalles.Where(x => x.IdSubReceta == subrecta.IDSubReceta).ToList();

                    //    foreach(var item in detalles)
                    //    {
                    //        detalle.Add(new Entities.DTOs.SubRecetaDetalle
                    //        {
                    //            IdDetalle = item.IdDetalle,
                    //            IdSubReceta = (int)item.IdSubReceta,
                    //            IdIngrediente = (int)item.IdIngrediente,
                    //            Cantidad = (int)item.Cantidad,
                    //            IdUnidaddeMedida = (int)item.IdUnidadDeMedida,
                    //            CoeficienteMerma = (int)item.CoeficienteMerma
                    //        });
                    //    }

                    //    subRecetas.Add(new SubReceta
                    //    {
                    //        IdSubReceta = subrecta.IDSubReceta,
                    //        IdComercio = subrecta.IdComercio,
                    //        Nombre = subrecta.Nombre,
                    //        IdUnidaddeMedida = subrecta.IDUnidaddeMedida,
                    //        Detalles = detalle
                    //    });
                    //}
                }
            }
            catch (Exception)
            {
                subRecetas = new List<SubReceta>();
            }

            return subRecetas;
        }

        public List<IngredienteMaestro> ListaCategoriaIngredientes()
        {
            List<IngredienteMaestro> ingredientes = new List<IngredienteMaestro>();

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //var response = context.ClasificacionIngredientes.Where(x => x.Estatus == true).ToList();

                    //foreach(var item in response)
                    //{
                    //    ingredientes.Add(new IngredienteMaestro
                    //    {
                    //        Id = item.IdClasificacion,
                    //        Nombre = item.Nombre
                    //    });
                    //}
                }
            }
            catch (Exception) { }

            return ingredientes;
        }

        public List<CategoriaDTO> ListaCategorias()
        {
            List<CategoriaDTO> objCat = new List<CategoriaDTO>();
            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    var response = context.TipoCategorias.ToList();

                    foreach (var item in response)
                    {
                        objCat.Add(new CategoriaDTO
                        {
                            Id = item.IdRegistro,
                            Pos = (int)item.Id,
                            Nivel = (int)item.Nivel,
                            IdPadre = (int)item.IdPadre,
                            Nombre = item.Nombre
                        });
                    }
                }
            }
            catch (Exception)
            {
                objCat = new List<CategoriaDTO>();
            }

            return objCat;
        }

        public List<TipoOfertaComercialDTO> ListaTipoOfertaComercial()
        {
            List<TipoOfertaComercialDTO> response = new List<TipoOfertaComercialDTO>();

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    var result = context.TipoOfertaComercials.ToList();

                    foreach (var item in result)
                    {
                        response.Add(new TipoOfertaComercialDTO
                        {
                            id = item.IdOferta,
                            elementName = item.Nombre
                        });
                    }
                }
            }catch(Exception ex)
            {
                response = new List<TipoOfertaComercialDTO>();
            }

            return response;
        }
        
        public bool Imagenes()
        
        
        
        {

            try
            {
                using(BravumEntities context = new BravumEntities())
                {
                    //var fotos = context.SPLISTAIMAGENES_PRODUCTOS();

                    //foreach(var item in fotos)
                    //{
                    //    var ruta = @"C:\FotosPruductos\" + Regex.Replace(item.Nombre, @"\s+", "") + ".jpeg";
                    //    string foto = item.FotoPrincipalAlta;
                    //    string convert = string.Empty;

                    //    var data = foto.Substring(11, 10);

                    //    switch (data)
                    //    {
                    //        case "png;base64":
                    //            convert = foto.Replace("data:image/png;base64,", String.Empty);
                    //            break;
                    //        case "jpeg;base6":
                    //            convert = foto.Replace("data:image/jpeg;base64,", String.Empty);
                    //            break;
                    //        case "jpg;base64":
                    //            convert = foto.Replace("data:image/jpg;base64,/", String.Empty);
                    //            break;
                    //    }





                    //    var bytes = Convert.FromBase64String(convert);
                    //    using (var imageFile = new FileStream(ruta, FileMode.Create))
                    //    {
                    //        imageFile.Write(bytes, 0, bytes.Length);
                    //        imageFile.Flush();
                    //    }
                    //}
                }
            }catch(Exception ex)
            {

            }

            return true;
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
