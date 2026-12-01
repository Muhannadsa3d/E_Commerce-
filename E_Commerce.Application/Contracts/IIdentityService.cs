using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> FindUserByEmail(string email);
        Task<Result<bool>> CheckPasswordAsync(string email, string password);
        Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto);
        Task<Result<IReadOnlyList<string>>> GetUserRoles(string email);


    }
}
