using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class SignalementRepository : ISignalementRepository
{
    private readonly string _connectionString;

    public SignalementRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<List<SignalementDTO>> GetSignalements()
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT id, raison, commentaire, date_signalement, traite, cible, cible_id, auteur_id
            FROM signalement
            WHERE traite = FALSE
            ORDER BY date_signalement;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        var signalements = new List<SignalementDTO>();
        while (await reader.ReadAsync())
            signalements.Add(Parse(reader));

        return signalements;
    }

    public async Task<bool> IsSignale(int auteurId, string cible, int cibleId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT 1 FROM signalement
            WHERE auteur_id = @auteurId AND cible = @cible AND cible_id = @cibleId;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("auteurId", auteurId);
        cmd.Parameters.AddWithValue("cible", cible);
        cmd.Parameters.AddWithValue("cibleId", cibleId);

        return await cmd.ExecuteScalarAsync() is not null;
    }

    public async Task<int> CreateSignalement(SignalementDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            INSERT INTO signalement (raison, commentaire, cible, cible_id, auteur_id)
            VALUES (@raison, @commentaire, @cible, @cibleId, @auteurId)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("raison", dto.Raison);
        cmd.Parameters.AddWithValue("commentaire", (object?)dto.Commentaire ?? DBNull.Value);
        cmd.Parameters.AddWithValue("cible", dto.Cible);
        cmd.Parameters.AddWithValue("cibleId", dto.CibleId);
        cmd.Parameters.AddWithValue("auteurId", dto.AuteurId);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task CloseSignalement(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("UPDATE signalement SET traite = TRUE WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private SignalementDTO Parse(NpgsqlDataReader r)
    {
        var ordCommentaire = r.GetOrdinal("commentaire");

        return new SignalementDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            Raison = r.GetString(r.GetOrdinal("raison")),
            Commentaire = r.IsDBNull(ordCommentaire) ? null : r.GetString(ordCommentaire),
            DateSignalement = r.GetDateTime(r.GetOrdinal("date_signalement")),
            Traite = r.GetBoolean(r.GetOrdinal("traite")),
            Cible = r.GetString(r.GetOrdinal("cible")),
            CibleId = r.GetInt32(r.GetOrdinal("cible_id")),
            AuteurId = r.GetInt32(r.GetOrdinal("auteur_id"))
        };
    }
}
