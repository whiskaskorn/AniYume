using System.IdentityModel.Tokens.Jwt;
using System.IO.Compression;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Data;
using DTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Models;

namespace Handlers;

public class JwtHandler
{
    IConfiguration _configuration;
    public JwtHandler(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    private string tokenSearch()
    {
        return _configuration.GetValue<string>("ApiKeys:JwtSecretKey") ?? throw new InvalidOperationException("Не задано JwtSecretKey!");
    }
    public string GenerateAccessToken(User user)
    {
        var jwtSecretKey = tokenSearch();
        List<Claim> claims = new List<Claim>
        {
            new Claim("Id",Convert.ToString(user.Id)),
            new Claim("Username", user.Username!),
            new Claim("Email", user.Email!),
            new Claim(ClaimTypes.Role,user.Roles![0])
        };
        var jwtToken = new JwtSecurityToken(
            expires: DateTime.UtcNow.AddHours(1),
            claims: claims,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
                SecurityAlgorithms.HmacSha256)
        );
        return new JwtSecurityTokenHandler().WriteToken(jwtToken);
    }
    
    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
    public void ConfigureToken(IServiceCollection serviceCollection)
    {
        var jwtSecretKey = tokenSearch();
        serviceCollection.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(
            o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey))
                };
            }
        );
    }

    public async Task<IResult> UpdateTokens(AppDbContext db,RefreshTokenDTO dtoToken)
    {
        if (string.IsNullOrWhiteSpace(dtoToken.RefreshToken))
        {
            return Results.BadRequest("RefreshToken не передано!");
        }
        
        var refreshTokenFromDb = await db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == dtoToken.RefreshToken);
        if(refreshTokenFromDb == null || refreshTokenFromDb.ExpiresOnUtc < DateTime.UtcNow)
        {
            return Results.BadRequest("Неправильний токен або термін придатності вийшов. Залогіньтесь знову!");
        }
        var user = await db.Users.FirstOrDefaultAsync(a => a.Id == refreshTokenFromDb.UserId);
        
        string jwtAccessToken = GenerateAccessToken(user!);
        refreshTokenFromDb.Token = GenerateRefreshToken();
        refreshTokenFromDb.ExpiresOnUtc = DateTime.UtcNow.AddDays(7);
        await db.SaveChangesAsync();

        return Results.Ok($"AccessToken: {jwtAccessToken} RefreshToken: {refreshTokenFromDb.Token}" );
    }
}