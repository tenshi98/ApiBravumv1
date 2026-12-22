using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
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
    public class UserController : ApiController
    {
        UserModel model = new UserModel();
        [HttpPost]
        [Route("Login")]
        
        public IHttpActionResult Login(LoginModel data)
        {
            var response = model.Login(data.usuario, data.password);

            return Ok(response);
        }

        [HttpPost]
        [Route("Edit")]

        public IHttpActionResult Edit(UserDTO data)
        {
            var response = model.EditUser(data);

            return Ok(response);
        }


        [HttpPost]
        [Route("Register")]
        public IHttpActionResult Register(RegisterModel data)
        {
            var response = model.Register(data.Nombres, data.Email, data.Password);

            return Ok(response);
        }

        [HttpPost]
        [Route("SendCode")]
        public IHttpActionResult SendCode(CodeVerificationModel data)
        {
            var response = model.SendVerificationCode(data.Correo, data.Codigo);

            return Ok(response);
        }

        [HttpGet]
        [Route("User/Verification/{email}")]
        public IHttpActionResult UpdateVerificationCode(string email)
        {
            var response = model.UpdateVerificationCode(email);

            return Ok(response);
        }

        [HttpPost]
        [Route("Login/User")]
        public IHttpActionResult LoginTempUser(TempUser user)
        {
            var response = model.LoginTempUser(user);

            return Ok(response);
        }

        [HttpPost]
        [Route("User")]
        public IHttpActionResult NewTempUser(TempUser user)
        {
            var response = model.NewTempUser(user);

            return Ok(response);
        }

        [HttpPost]
        [Route("User/Edit")]
        public IHttpActionResult EditTempUser(TempUser user)
        {
            var response = model.EditTempUser(user);

            return Ok(response);
        }

        [HttpPost]
        [Route("Products")]
        public IHttpActionResult likeProducts(LikedProducts data)
        {
            var response = model.likeProducts(data);

            return Ok(response);
        }

        [HttpGet]
        [Route("Products/{sndevice}/{menuId}")]
        public IHttpActionResult getLikedProducts(string sndevice, int menuId)
        {
            var response = model.getLikedProducts(sndevice, menuId);

            return Ok(response);
        }

        [HttpPost]
        [Route("Qualities")]
        public IHttpActionResult LikedQualities(LikedQualities data)
        {
            var response = model.LikedQualities(data);

            return Ok(response);
        }

        [HttpGet]
        [Route("Qualities/{email}")]
        public IHttpActionResult ListLikedQualities(string email)
        {
            var response = model.getLikedQualities(email);

            return Ok(response);
        }
    }
}
