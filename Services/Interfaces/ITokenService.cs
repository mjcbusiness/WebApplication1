namespace WebApplication1.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string username);
    }
}
