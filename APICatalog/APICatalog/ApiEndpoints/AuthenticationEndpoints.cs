using APICatalog.Models;
using APICatalog.Services;

namespace APICatalog.ApiEndpoints;

public static class AuthenticationEndpoints
{
    public static void MapAuthenticationEndpoints(this WebApplication app)
    {
        app.MapPost("/login", (UserModel userModel, ITokenService tokenService) =>
        {
            if (userModel is null) return Results.BadRequest("Inválid credentials");

            if (userModel.UserName == "renan" && userModel.Password == "ratoDeBike@123")
            {
                var tokenString = tokenService.GenerateToken(app.Configuration["Jwt:Key"], app.Configuration["Jwt:Issuer"], app.Configuration["Jwt:Audience"], userModel);

                return Results.Ok(new { token = tokenString });
            }
            else
            {
                return Results.BadRequest("Inválid credentials");
            }
        }).WithTags("Login");
    }
}
