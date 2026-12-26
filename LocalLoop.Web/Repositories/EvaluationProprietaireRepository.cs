using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class EvaluationProprietaireRepository : IEvaluationProprietaireRepository
{
    private readonly string _connectionString;

    private const string SelectBase = @"
        SELECT e.id, e.note_proprietaire, e.commentaire_proprietaire, e.date_evaluation,
               e.proprietaire_id, e.commande_id, e.auteur_id,
               u.prenom || ' ' || LEFT(u.nom, 1) || '.' AS auteur_nom
        FROM evaluation_proprietaire e
        JOIN utilisateur u ON u.id = e.auteur_id";

    public EvaluationProprietaireRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<EvaluationProprietaireDTO?> GetEvaluation(int id)
    {
        return (await ReadEvaluations("e.id = @id", id)).FirstOrDefault();
    }

    public async Task<List<EvaluationProprietaireDTO>> GetEvaluationsByProprietaire(int proprietaireId)
    {
        return await ReadEvaluations("e.proprietaire_id = @id", proprietaireId);
    }

    public async Task<bool> IsEvaluee(int commandeId, int auteurId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(
            "SELECT 1 FROM evaluation_proprietaire WHERE commande_id = @commandeId AND auteur_id = @auteurId;", conn);
        cmd.Parameters.AddWithValue("commandeId", commandeId);
        cmd.Parameters.AddWithValue("auteurId", auteurId);

        return await cmd.ExecuteScalarAsync() is not null;
    }

    public async Task<int> CreateEvaluation(EvaluationProprietaireDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            INSERT INTO evaluation_proprietaire (note_proprietaire, commentaire_proprietaire, proprietaire_id, commande_id, auteur_id)
            VALUES (@note, @commentaire, @proprietaireId, @commandeId, @auteurId)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("note", dto.NoteProprietaire);
        cmd.Parameters.AddWithValue("commentaire", (object?)dto.CommentaireProprietaire ?? DBNull.Value);
        cmd.Parameters.AddWithValue("proprietaireId", dto.ProprietaireId);
        cmd.Parameters.AddWithValue("commandeId", dto.CommandeId);
        cmd.Parameters.AddWithValue("auteurId", dto.AuteurId);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private async Task<List<EvaluationProprietaireDTO>> ReadEvaluations(string filtre, int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand($"{SelectBase} WHERE {filtre} ORDER BY e.id DESC;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();

        var evaluations = new List<EvaluationProprietaireDTO>();
        while (await reader.ReadAsync())
            evaluations.Add(Parse(reader));

        return evaluations;
    }

    private EvaluationProprietaireDTO Parse(NpgsqlDataReader r)
    {
        var ordCommentaire = r.GetOrdinal("commentaire_proprietaire");

        return new EvaluationProprietaireDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            NoteProprietaire = r.GetInt32(r.GetOrdinal("note_proprietaire")),
            CommentaireProprietaire = r.IsDBNull(ordCommentaire) ? null : r.GetString(ordCommentaire),
            DateEvaluation = r.GetDateTime(r.GetOrdinal("date_evaluation")),
            ProprietaireId = r.GetInt32(r.GetOrdinal("proprietaire_id")),
            CommandeId = r.GetInt32(r.GetOrdinal("commande_id")),
            AuteurId = r.GetInt32(r.GetOrdinal("auteur_id")),
            AuteurNom = r.GetString(r.GetOrdinal("auteur_nom"))
        };
    }
}
