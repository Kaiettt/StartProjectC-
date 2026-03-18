namespace KShop.ApplicationCore.Interfaces;

public interface ITokenService
{
    string CreateToken(string userName);
}
