using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface IEvaluationProprietaireRepository
{
    Task<EvaluationProprietaireDTO?> GetEvaluation(int id);
    Task<List<EvaluationProprietaireDTO>> GetEvaluationsByProprietaire(int proprietaireId);
    Task<bool> IsEvaluee(int commandeId, int auteurId);
    Task<int> CreateEvaluation(EvaluationProprietaireDTO dto);
}
