using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class CommandeRepository : ICommandeRepository
{
    private readonly string _connectionString;

    private const string SelectBase = @"
        SELECT c.id, c.date_debut, c.date_fin, c.montant, c.paiement,
               c.statut, c.raison_refus, c.objet_id, c.locateur_id,
               u.prenom || ' ' || u.nom AS locateur_nom
        FROM commande c
        JOIN objet o ON o.id = c.objet_id
        JOIN utilisateur u ON u.id = c.locateur_id";

    public CommandeRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<CommandeDTO?> GetCommande(int id)
    {
        return (await ReadCommandes("c.id = @id", id)).FirstOrDefault();
    }

    public async Task<List<CommandeDTO>> GetCommandesByLocateur(int locateurId)
    {
        return await ReadCommandes("c.locateur_id = @id", locateurId);
    }

    public async Task<List<CommandeDTO>> GetCommandesByProprietaire(int proprietaireId)
    {
        return await ReadCommandes("o.proprietaire_id = @id", proprietaireId);
    }

    public async Task<bool> IsObjetReserve(int objetId, DateOnly debut, DateOnly fin)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT 1 FROM commande
            WHERE objet_id = @objetId
              AND statut IN ('EnAttente', 'AttentePaiement', 'Confirmee')
              AND date_debut <= @fin
              AND date_fin >= @debut
            LIMIT 1;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("objetId", objetId);
        cmd.Parameters.AddWithValue("debut", debut);
        cmd.Parameters.AddWithValue("fin", fin);

        return await cmd.ExecuteScalarAsync() is not null;
    }

    public async Task CreateCommandes(List<CommandeDTO> dtos)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        const string sql = @"
            INSERT INTO commande (date_debut, date_fin, montant, statut, objet_id, locateur_id)
            VALUES (@dateDebut, @dateFin, @montant, @statut, @objetId, @locateurId);

            DELETE FROM panier_objet
            WHERE objet_id = @objetId
              AND panier_id = (SELECT id FROM panier WHERE utilisateur_id = @locateurId);";

        foreach (var dto in dtos)
        {
            await using var cmd = new NpgsqlCommand(sql, conn, transaction);
            cmd.Parameters.AddWithValue("dateDebut", dto.DateDebut);
            cmd.Parameters.AddWithValue("dateFin", dto.DateFin);
            cmd.Parameters.AddWithValue("montant", dto.Montant);
            cmd.Parameters.AddWithValue("statut", dto.Statut);
            cmd.Parameters.AddWithValue("objetId", dto.ObjetId);
            cmd.Parameters.AddWithValue("locateurId", dto.LocateurId);
            await cmd.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    public async Task UpdateCommande(CommandeDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            UPDATE commande
            SET statut = @statut, paiement = @paiement, raison_refus = @raisonRefus
            WHERE id = @id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", dto.Id);
        cmd.Parameters.AddWithValue("statut", dto.Statut);
        cmd.Parameters.AddWithValue("paiement", (object?)dto.Paiement ?? DBNull.Value);
        cmd.Parameters.AddWithValue("raisonRefus", (object?)dto.RaisonRefus ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<List<CommandeDTO>> ReadCommandes(string filtre, int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand($"{SelectBase} WHERE {filtre} ORDER BY c.id DESC;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();

        var commandes = new List<CommandeDTO>();
        while (await reader.ReadAsync())
            commandes.Add(Parse(reader));

        return commandes;
    }

    private CommandeDTO Parse(NpgsqlDataReader r)
    {
        var ordPaiement = r.GetOrdinal("paiement");
        var ordRaison = r.GetOrdinal("raison_refus");

        return new CommandeDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            DateDebut = r.GetFieldValue<DateOnly>(r.GetOrdinal("date_debut")),
            DateFin = r.GetFieldValue<DateOnly>(r.GetOrdinal("date_fin")),
            Montant = r.GetDecimal(r.GetOrdinal("montant")),
            Paiement = r.IsDBNull(ordPaiement) ? null : r.GetString(ordPaiement),
            Statut = r.GetString(r.GetOrdinal("statut")),
            RaisonRefus = r.IsDBNull(ordRaison) ? null : r.GetString(ordRaison),
            ObjetId = r.GetInt32(r.GetOrdinal("objet_id")),
            LocateurId = r.GetInt32(r.GetOrdinal("locateur_id")),
            LocateurNom = r.GetString(r.GetOrdinal("locateur_nom"))
        };
    }
}
