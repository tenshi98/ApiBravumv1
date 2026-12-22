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
    public class UserModel
    {
        IUserService model = UserService.Instance;

        public UserDTO Login(string user, string password)
        {
            var response = model.Login(user, password);
            return response;
        }

        public UserDTO EditUser(UserDTO user)
        {
            var response = model.EditUser(user);
            return response;
        }

        public bool Register(string nombre, string email, string password)
        {
            var response = model.Register(nombre, email, password);
            return response;
        }

        public bool SendVerificationCode(string email, string code)
        {
            var response = model.SendVerificationCode(email, code);
            return response;
        }

        public GeneralResponse<TempUser> NewTempUser(TempUser user)
        {
            var response = model.NewTempUser(user);
            return response;
        }

        public bool UpdateVerificationCode(string email)
        {
            return model.UpdateVerificationCode(email);
        }

        public GeneralResponse<TempUser> LoginTempUser(TempUser user)
        {
            return model.LoginTempUser(user);
        }
        public GeneralResponse<TempUser> EditTempUser(TempUser user)
        {
            return model.EditTempUser(user);
        }

        public bool likeProducts(LikedProducts data)
        {
            var response = model.likeProducts(data);
            return response;
        }

        public List<int> getLikedProducts(string sndevice, int menuId)
        {
            var response = model.getLikedProducts(sndevice, menuId);
            return response;
        }

        public bool LikedQualities(LikedQualities data)
        {
            var response = model.LikedQualities(data);
            return response;
        }

        public List<ListLikedQualities> getLikedQualities(string email)
        {
            return model.getLikedQualities(email);
        }
    }
}
