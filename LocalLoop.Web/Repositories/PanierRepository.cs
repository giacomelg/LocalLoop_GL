using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class PanierRepository : IPanierRepository
{
    private readonly string _connectionString;

    public PanierRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<PanierDTO?> GetPanier(int utilisateurId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT p.id, p.date_ajout, p.utilisateur_id, po.objet_id
            FROM panier p
            LEFT JOIN panier_objet po ON po.panier_id = p.id
            WHERE p.utilisateur_id = @utilisateurId
            ORDER BY po.objet_id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("utilisateurId", utilisateurId);
        await using var reader = await cmd.ExecuteReaderAsync();

        PanierDTO? panier = null;
        while (await reader.ReadAsync())
        {
            panier ??= new PanierDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                DateAjout = reader.GetDateTime(reader.GetOrdinal("date_ajout")),
                UtilisateurId = reader.GetInt32(reader.GetOrdinal("utilisateur_id"))
            };

            var ordObjet = reader.GetOrdinal("objet_id");
            if (!reader.IsDBNull(ordObjet))
                panier.ObjetIds.Add(reader.GetInt32(ordObjet));
        }

        return panier;
    }

    public async Task AddObjet(int utilisateurId, int objetId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            INSERT INTO panier (utilisateur_id)
            VALUES (@utilisateurId)
            ON CONFLICT (utilisateur_id) DO UPDATE SET date_ajout = NOW()
            RETURNING id;";

        await using var transaction = await conn.BeginTransactionAsync();

        await using var cmdPanier = new NpgsqlCommand(sql, conn, transaction);
        cmdPanier.Parameters.AddWithValue("utilisateurId", utilisateurId);
        var panierId = (int)(await cmdPanier.ExecuteScalarAsync())!;

        await using var cmdObjet = new NpgsqlCommand(
            "INSERT INTO panier_objet (panier_id, objet_id) VALUES (@panierId, @objetId) ON CONFLICT DO NOTHING;",
            conn, transaction);
        cmdObjet.Parameters.AddWithValue("panierId", panierId);
        cmdObjet.Parameters.AddWithValue("objetId", objetId);
        await cmdObjet.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
    }

    public async Task DeleteObjet(int utilisateurId, int objetId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            DELETE FROM panier_objet
            WHERE objet_id = @objetId
              AND panier_id = (SELECT id FROM panier WHERE utilisateur_id = @utilisateurId);";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("objetId", objetId);
        cmd.Parameters.AddWithValue("utilisateurId", utilisateurId);
        await cmd.ExecuteNonQueryAsync();
    }
}
