using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface ISignalementRepository
{
    Task<List<SignalementDTO>> GetSignalements();
    Task<bool> IsSignale(int auteurId, string cible, int cibleId);
    Task<int> CreateSignalement(SignalementDTO dto);
    Task CloseSignalement(int id);
}
