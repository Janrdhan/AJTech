namespace SrrEdu.Services
{
    public interface IJwtService
    {
        string GenerateToken(Guid userId, string phone);
        string GenerateRefreshToken();
    }
}
