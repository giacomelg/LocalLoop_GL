using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface IObjetRepository
{
    Task<ObjetDTO?> GetObjet(int id);
    Task<List<ObjetDTO>> GetObjetsByUser(int proprietaireId);
    Task<List<ObjetDTO>> SearchObjets(string nom, int categorieId);
    Task<int> CreateObjet(ObjetDTO dto);
    Task UpdateObjet(ObjetDTO dto);
    Task DeleteObjet(int id);
}
