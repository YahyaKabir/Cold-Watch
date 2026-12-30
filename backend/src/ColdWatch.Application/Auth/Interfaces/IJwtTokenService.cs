namespace ColdWatch.Application.Auth.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(
        int userId,
        string role,
        IEnumerable<int> locationIds,
        IEnumerable<int> roomIds);
}