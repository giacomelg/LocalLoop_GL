using LocalLoop.Web.DTO;

namespace LocalLoop.Web.Repositories.Interface;

public interface ICommandeRepository
{
    Task<CommandeDTO?> GetCommande(int id);
    Task<List<CommandeDTO>> GetCommandesByLocateur(int locateurId);
    Task<List<CommandeDTO>> GetCommandesByProprietaire(int proprietaireId);
    Task<bool> IsObjetReserve(int objetId, DateOnly debut, DateOnly fin);
    Task CreateCommandes(List<CommandeDTO> dtos);
    Task UpdateCommande(CommandeDTO dto);
}
