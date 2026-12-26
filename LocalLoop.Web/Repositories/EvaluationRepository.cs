using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class EvaluationRepository : IEvaluationRepository
{
    private readonly string _connectionString;

    private const string SelectBase = @"
        SELECT e.id, e.note_objet, e.commentaire_objet, e.date_evaluation,
               e.objet_id, e.commande_id, e.auteur_id,
               u.prenom || ' ' || LEFT(u.nom, 1) || '.' AS auteur_nom
        FROM evaluation e
        JOIN utilisateur u ON u.id = e.auteur_id";

    public EvaluationRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<EvaluationDTO?> GetEvaluation(int id)
    {
        return (await ReadEvaluations("e.id = @id", id)).FirstOrDefault();
    }

    public async Task<List<EvaluationDTO>> GetEvaluationsByObjet(int objetId)
    {
        return await ReadEvaluations("e.objet_id = @id", objetId);
    }

    public async Task<bool> IsEvaluee(int commandeId, int auteurId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(
            "SELECT 1 FROM evaluation WHERE commande_id = @commandeId AND auteur_id = @auteurId;", conn);
        cmd.Parameters.AddWithValue("commandeId", commandeId);
        cmd.Parameters.AddWithValue("auteurId", auteurId);

        return await cmd.ExecuteScalarAsync() is not null;
    }

    public async Task<int> CreateEvaluation(EvaluationDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            INSERT INTO evaluation (note_objet, commentaire_objet, objet_id, commande_id, auteur_id)
            VALUES (@note, @commentaire, @objetId, @commandeId, @auteurId)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("note", dto.NoteObjet);
        cmd.Parameters.AddWithValue("commentaire", (object?)dto.CommentaireObjet ?? DBNull.Value);
        cmd.Parameters.AddWithValue("objetId", dto.ObjetId);
        cmd.Parameters.AddWithValue("commandeId", dto.CommandeId);
        cmd.Parameters.AddWithValue("auteurId", dto.AuteurId);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private async Task<List<EvaluationDTO>> ReadEvaluations(string filtre, int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand($"{SelectBase} WHERE {filtre} ORDER BY e.id DESC;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();

        var evaluations = new List<EvaluationDTO>();
        while (await reader.ReadAsync())
            evaluations.Add(Parse(reader));

        return evaluations;
    }

    private EvaluationDTO Parse(NpgsqlDataReader r)
    {
        var ordCommentaire = r.GetOrdinal("commentaire_objet");

        return new EvaluationDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            NoteObjet = r.GetInt32(r.GetOrdinal("note_objet")),
            CommentaireObjet = r.IsDBNull(ordCommentaire) ? null : r.GetString(ordCommentaire),
            DateEvaluation = r.GetDateTime(r.GetOrdinal("date_evaluation")),
            ObjetId = r.GetInt32(r.GetOrdinal("objet_id")),
            CommandeId = r.GetInt32(r.GetOrdinal("commande_id")),
            AuteurId = r.GetInt32(r.GetOrdinal("auteur_id")),
            AuteurNom = r.GetString(r.GetOrdinal("auteur_nom"))
        };
    }
}
