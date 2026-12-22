using BravumCore.Data.Interfaces;
using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using BravumCore.Model;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI;
using static Google.Apis.Requests.BatchRequest;

namespace BravumCore.Data.Implementations
{
    public class UserService : IUserService
    {
        private string rutaImagenes = ConfigurationManager.AppSettings["urlProduct"].ToString();
        private static UserService instance;
        private UserService()
        {
        }
        public static UserService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new UserService();
                }
                return instance;
            }
        }
        public UserDTO Login(string user, string password)
        {
            UserDTO response = new UserDTO();
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var result = context.Usuarios.Where(x => x.Correo == user && x.Contraseña == password).FirstOrDefault();

                    if (!Equals(result, null))
                    {
                       
                        response.Id = result.Id;
                        response.Nombre = result.Nombre + " " + result.APaterno + " " + result.AMaterno;
                        response.Correo = result.Correo;
                        response.Imagen = result.Imagen;
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return response;
        }

        public bool Register(string nombre, string email, string password)
        {
            bool result = false;

            try
            {
                string[] datos = nombre.Split(' ');
                using (BravumEntities context = new BravumEntities())
                {
                    Usuario user = new Usuario();
                    user.Nombre = datos[0];
                    user.APaterno = datos[1];
                    user.AMaterno = "";
                    user.Correo = email;
                    user.Imagen = "";
                    user.Contraseña = password;
                    user.Estatus = true;
                    context.Usuarios.Add(user);
                    context.SaveChanges();

                    result = true;
                }
            }
            catch (Exception ex)
            {
                result = false;
            }

            return result;
        }

        public bool SendVerificationCode(string email, string code)
        {
            string smtpServer = ConfigurationManager.AppSettings["smtp"].ToString();
            int smtpPort = 587; // Puertos comunes: 587 para TLS o 465 para SSL
            string emailServer = ConfigurationManager.AppSettings["UserMail"].ToString();
            string password = ConfigurationManager.AppSettings["UserPass"].ToString(); ;

            // Crear un mensaje de correo electrónico
            MailMessage message = new MailMessage();
            message.From = new MailAddress(emailServer);
            message.To.Add(email);
            message.Subject = "Activación de cuenta Bravum.";
            message.Body = "Bienvenido a Bravum, tu código es: " +  code;

            // Configura el cliente SMTP
            SmtpClient client = new SmtpClient(smtpServer);
            client.Port = smtpPort;
            client.Credentials = new NetworkCredential(emailServer, password);
            client.EnableSsl = true; // Habilita SSL/TLS (puede variar según tu servidor)
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(ValidateServerCertificate);

            try
            {
                // Envía el correo electrónico
                client.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public static bool ValidateServerCertificate(Object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public GeneralResponse<TempUser> NewTempUser(TempUser user) 
        {
            GeneralResponse < TempUser > response = new GeneralResponse<TempUser>();
            TempUser tempUser = new TempUser();
            Random random = new Random();
            try
            {
                using (BravumEntities context = new BravumEntities())
                {

                    var userData = context.UsuarioTemporals.Where(x => x.Email == user.email).FirstOrDefault();

                    if (userData != null)
                    {
                        if ((bool)!userData.Verificado)
                        {
                            response.error = true;
                            response.description = "Su cuenta no ha sido verificada, favor de contactar al administrador!";
                            return response;
                        }

                        if ((bool)userData.Verificado && userData.Estatus)
                        {
                            response.error = true;
                            response.description = "Su cuenta ya está registrada, favor de contactar al administrador!";
                            return response;
                        }
                    }

                    UsuarioTemporal temporal = new UsuarioTemporal
                    {
                        Nombre = user.name,
                        Email = user.email,
                        Contrasena = user.password,
                        Telefono = user.phoneNumber,
                        TipoIdioma = user.lenguajeType,
                        TipoMoneda = user.moneyType,
                        PerfilInvitado = false,
                        Verificado = false,
                        Code = random.Next(100000, 999999),
                        Estatus = true
                    };

                    context.UsuarioTemporals.Add(temporal);
                    context.SaveChanges();

                    string base64String = temporal.Email; // Cadena en Base64 a decodificar
                    byte[] data = Convert.FromBase64String(base64String);
                    string emailUser = System.Text.Encoding.UTF8.GetString(data);


                    SendVerificationCode(emailUser, temporal.Code.ToString());


                    
                    tempUser.name = user.name;
                    tempUser.email = emailUser;
                    tempUser.phoneNumber = user.phoneNumber;
                    tempUser.code = (int)temporal.Code;

                    response.Response = tempUser;
                    response.error = false;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.error = true;
                response.description = ex.Message;
                return response;
            }
        }

        public bool UpdateVerificationCode(string email)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var user = context.UsuarioTemporals.SingleOrDefault(x => x.Email == email);
                    user.Verificado = true;
                    context.SaveChanges();
                }

                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public GeneralResponse<TempUser> LoginTempUser(TempUser user)
        {
            GeneralResponse<TempUser> response = new GeneralResponse<TempUser>();
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var userTemp = context.UsuarioTemporals.SingleOrDefault(x => x.Email == user.email && x.Contrasena == user.password);

                    if(userTemp != null)
                    {
                        if (!(bool)userTemp.Verificado)
                        {
                            response.error = true;
                            response.description = "Su cuenta no ha sido verificada, favor de contactar al administrador!";
                            return response;
                        }

                        TempUser tempUser = new TempUser
                        {
                            name = userTemp.Nombre,
                            phoneNumber = userTemp.Telefono,
                            email = userTemp.Email,
                            moneyType = userTemp.TipoMoneda,
                            lenguajeType = userTemp.TipoIdioma,
                            invitatedUser = userTemp.PerfilInvitado
                        };

                        response.Response = tempUser;
                        response.error = false;

                        return response;
                    }
                    else
                    {
                        response.error = true;
                        response.description = "Usuario/contraseña incorrecto.";
                    }

                    return response;
                }
            }
            catch (Exception ex)
            {
                response.error = true;
                response.description = ex.Message;
                return response;
            }
        }
        public GeneralResponse<TempUser> EditTempUser(TempUser user)
        {

            GeneralResponse<TempUser> response = new GeneralResponse<TempUser>();
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var userInformation = context.UsuarioTemporals.SingleOrDefault(x => x.Email == user.email);
                    userInformation.TipoIdioma = user.lenguajeType;
                    userInformation.TipoMoneda = user.moneyType;
                    context.SaveChanges();

                    TempUser tempUser = new TempUser
                    {
                        name = userInformation.Nombre,
                        phoneNumber = userInformation.Telefono,
                        email = userInformation.Email,
                        moneyType = userInformation.TipoMoneda,
                        lenguajeType = userInformation.TipoIdioma,
                        invitatedUser = userInformation.PerfilInvitado
                    };

                    response.Response = tempUser;
                    response.error = false;

                    return response;
                }
            }
            catch (Exception ex)
            {
                response.error = true;
                response.description = ex.Message;
                return response;
            }
        }
        public bool likeProducts(LikedProducts data)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    context.SPPRODUCTOS_FAVORITOS(data.sndevice, data.menuId, data.productId, data.status);

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<int> getLikedProducts(string sndevice, int menuId)
        {
            List<int> list = new List<int>();

            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var user = context.UsuarioTemporals.SingleOrDefault(x => x.Email == sndevice);
                    var dishList = context.ProductosFavoritos.Where(x => x.IdCarta == menuId && x.UsuarioTemporal.Email == sndevice && x.Estatus == true).ToList();
                    foreach (var item in dishList)
                    {
                        var dish = context.Productos.Where(x => x.IdProducto == item.IdProducto).First();
                        list.Add(dish.IdProducto);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return list;
        }
        public bool LikedQualities(LikedQualities data)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    var user = context.UsuarioTemporals.SingleOrDefault(x => x.Email == data.email);
                    var quality = context.MisCualidadesFuncionales.SingleOrDefault(x => x.IdUsuarioTemporal == user.Id && x.IdUnidadDeMedida == data.unityMesureId && x.IdCualidad == data.qualityId && x.Estatus);

                    if (quality != null)
                    {
                        quality.Max = data.max;
                        quality.Min = data.min;
                        quality.Texto = data.text;
                        quality.Logico = data.logic;
                        quality.Estatus = data.status;

                        context.SaveChanges();
                    }
                    else
                    {
                        MisCualidadesFuncionale misCualidades = new MisCualidadesFuncionale
                        {
                            Max = data.max,
                            Min = data.min,
                            Texto = data.text,
                            Logico = data.logic,
                            Estatus = true,
                            IdUnidadDeMedida = data.unityMesureId,
                            IdCualidad = data.qualityId,
                            IdUsuarioTemporal = user.Id
                        };

                        context.MisCualidadesFuncionales.Add(misCualidades);
                        context.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<ListLikedQualities> getLikedQualities(string email)
        {
            List<ListLikedQualities> list = new List<ListLikedQualities>();
            try
            {
                using(BravumEntities bravumEntities = new BravumEntities())
                {
                    var listQualities = bravumEntities.SPLISTA_MIS_CUALIDADES(email  ).ToList();

                    foreach(var item in listQualities)
                    {
                        list.Add(new ListLikedQualities
                        {
                            IdCualidad = item.IdCualidad,
                            IdUnidad = item.IdUnidadDeMedida,
                            TipoUnidad = item.DescripcionCorta,
                            Unidad = item.Descripcion,
                            max = (int)item.Max,
                            min = (int)item.Min,
                            text = item.Texto,
                            logic = item.Logico
                        });
                    }
                }

                return list;
            }catch(Exception e)
            {
                return list;
            }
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


        public UserDTO EditUser(UserDTO user)
        {
            try
            {
                using (BravumEntities context = new BravumEntities())
                {
                    string[] nombres = user.Nombre.Split(' ');
                    string nombre = "";
                    string apaterno = "";
                    string amaterno = "";

                   
                    nombre = string.IsNullOrEmpty(nombres[0]) ?  "-" : nombres[0];
                    apaterno = string.IsNullOrEmpty(nombres[1]) ? "-" : nombres[1];
                    amaterno = "";

                    var userInformation = context.Usuarios.SingleOrDefault(x => x.Id == user.Id);
                    userInformation.Nombre = nombre;
                    userInformation.APaterno = apaterno;
                    userInformation.AMaterno = amaterno;
                    context.SaveChanges();

                    UserDTO tempUser = new UserDTO
                    {
                        Id = userInformation.Id,
                        Nombre = userInformation.Nombre + " " + userInformation.APaterno,
                        Correo = userInformation.Correo,
                        Imagen = userInformation.Imagen
                    };

                    
                    return tempUser;
                }
            }
            catch (Exception ex)
            {
                return new UserDTO();
            }
        }

    }
}
