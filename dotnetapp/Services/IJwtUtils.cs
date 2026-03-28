using CommonLibrary.Models;

namespace dotnetapp.Services
{
    public interface IJwtUtils
    {
        string GenerateToken(string username, UserRole role);
        string GenerateTokenWithClaims(string username, Dictionary<string, object> claims);
        bool ValidateToken(string token);
        string ExtractUsername(string token);
        Dictionary<string, object> ExtractClaims(string token);
    }
}
