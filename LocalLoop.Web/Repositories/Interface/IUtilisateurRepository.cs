using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface IUtilisateurRepository
{
    Task<UtilisateurDTO?> GetUser(int id);
    Task<UtilisateurDTO?> GetUserByEmail(string email);
    Task<bool> EmailExists(string email);
    Task<int> CreateUser(UtilisateurDTO dto);
    Task UpdateUser(UtilisateurDTO dto);
}
