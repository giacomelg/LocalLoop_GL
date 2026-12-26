using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface ICategorieRepository
{
    Task<List<CategorieDTO>> GetCategories();
    Task<CategorieDTO?> GetCategorie(int id);
    Task<bool> IsUtilisee(int id);
    Task<int> CreateCategorie(CategorieDTO dto);
    Task DeleteCategorie(int id);
}
