using System.Data.SqlTypes;
using Microsoft.AspNetCore.Identity;
using OneOf;
using OneOf.Types;
using YHMIS.Identity.Application.Authentication.Commands;
using YHMIS.Identity.Application.Authentication.Dtos;
using YHMIS.Identity.Application.Authentication.Extensions;
using YHMIS.Identity.Application.Authentication.Results;

namespace YHMIS.Identity.Application.Authentication.Login;

public sealed class LoginHandler(UserManager<User> userManager)
{
    public async Task<OneOf<Success<UserDto>, 
    Unauthorized, 
    WrongPassword,
    NotFound,
    Shared.Results.Error>> 
    Handle(AuthCommand request,
    CancellationToken cancellationToken)
    {
        User? user = null;
        try
        {
            user = await userManager.FindByEmailAsync(
                request.Email);
        
        }catch(SqlTypeException e)
        {
            return new Shared.Results.Error("????", e.Message, e);
        }

        if (user is null)
            return new NotFound();
        
        if(!user.IsActive)
            return new Unauthorized();

        var valid = await userManager.CheckPasswordAsync(user,
        request.Password);  

        if (!valid)
            return new WrongPassword();

        var roles = await userManager.GetRolesAsync(user);

        return new Success<UserDto>(user.UserToDto(roles));
    }
}