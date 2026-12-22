using BravumCore.Entities.DTOs;
using BravumCore.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Data.Interfaces
{
    public interface IUserService
    {
        UserDTO Login(string user, string password);
        bool Register(string nombre, string email, string password);
        bool SendVerificationCode(string email, string code);
        GeneralResponse<TempUser> NewTempUser(TempUser user);
        bool UpdateVerificationCode(string email);
        GeneralResponse<TempUser> LoginTempUser(TempUser user);
        GeneralResponse<TempUser> EditTempUser(TempUser user);
        bool likeProducts(LikedProducts data);
        List<int> getLikedProducts(string sndevice, int menuId);
        bool LikedQualities(LikedQualities data);
        List<ListLikedQualities> getLikedQualities(string email);
        UserDTO EditUser(UserDTO user);
    }
}
