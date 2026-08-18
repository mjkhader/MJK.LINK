using Link.BusinessModel.Auth.Token;
using Link.BusinessModel.Core.Auth.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Link.BusinessService.Auth
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(RegisterModel model);
        Task<AuthModel> GetTokenAsync(TokenRequestModel model);
        Task<string> AddRoleAsync(AddRoleModel model);


    }
}
