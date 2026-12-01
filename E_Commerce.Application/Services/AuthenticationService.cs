using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService identityService;
        private readonly ITokenService tokenService;

        public AuthenticationService(IIdentityService identityService , ITokenService tokenService)
        {
            this.identityService = identityService; 
            this.tokenService = tokenService;
        }

        

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
        {

            var userResult = await identityService.FindUserByEmail(loginDto.Email);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);

            var passwordResult = await identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password); 
            if (!passwordResult.IsSuccess)
                return Result<UserDto>.Fail(passwordResult.Errors);

            if (!passwordResult.data)
                return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email Or Password"));

            var user = userResult.data;
            var roles = await identityService.GetUserRoles(user.Email);
            var token = tokenService.CreateToken(user.Id, user.Email, user.UserName, roles.data);

            return new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token

            };

        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
        {
            var userResult = await identityService.CreateUserAsync(registerDto);
            if (!userResult.IsSuccess) 
            { 
                return Result<UserDto>.Fail(userResult.Errors);
            }
            var user = userResult.data;
            var roles = await identityService.GetUserRoles(user.Email);
            var token = tokenService.CreateToken(user.Id, user.Email, user.UserName, roles.data);

            return Result<UserDto>.Ok(new UserDto()
            {
                DisplayName = userResult.data.DisplayName,
                Email = userResult.data.Email,
                Token = token

            });





        }
    }
}
