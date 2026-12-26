using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface IEvaluationRepository
{
    Task<EvaluationDTO?> GetEvaluation(int id);
    Task<List<EvaluationDTO>> GetEvaluationsByObjet(int objetId);
    Task<bool> IsEvaluee(int commandeId, int auteurId);
    Task<int> CreateEvaluation(EvaluationDTO dto);
}
