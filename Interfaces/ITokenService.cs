using System;
using Car_House.Models;

namespace Car_House.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(AppUser user, IList<string> roles);
    (string RawToken, string TokenHash) GenerateRefreshToken();
    string HashToken(string RawToken);
}
