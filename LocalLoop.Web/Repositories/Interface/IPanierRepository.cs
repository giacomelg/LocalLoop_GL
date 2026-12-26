using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface IPanierRepository
{
    Task<PanierDTO?> GetPanier(int utilisateurId);
    Task AddObjet(int utilisateurId, int objetId);
    Task DeleteObjet(int utilisateurId, int objetId);
}
