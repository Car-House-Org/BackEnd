using System;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Car_House.Helpers;
using Car_House.Interfaces;
using Car_House.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Car_House.Services;

public class TokenService : ITokenService
{
    private readonly JwtOptions jwt;
    public TokenService(IOptions<JwtOptions> jwtOptions)
    {
        jwt = jwtOptions.Value;
    }

    public (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(AppUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
          new(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
          new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
          new(ClaimTypes.NameIdentifier,user.Id.ToString()),
          new("fullName", user.FullName)
        };

        if (!string.IsNullOrEmpty(user.Email))
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));

        if (!string.IsNullOrEmpty(user.PhoneNumber))
            claims.Add(new Claim("PhoneNumber", user.PhoneNumber));

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }


        var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
        var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(jwt.AccessTokenMinutes);


        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);


    }

    public (string RawToken, string TokenHash) GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var rawToken = Convert.ToBase64String(bytes);
        return (rawToken, HashToken(rawToken));
    }

    public string HashToken(string RawToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(RawToken));
        return Convert.ToHexString(bytes);
    }
}
