using LocalLoop.Web.Models;
using Npgsql;

namespace LocalLoop.Web.DataServices;

/// <summary>
/// COUCHE 5 du schema : seule couche qui parle a PostgreSQL.
/// Aucune autre classe du projet n'ouvre de connexion a la base.
/// </summary>
public class ObjetRepository
{
    private readonly string _connectionString;

    public ObjetRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<List<Objet>> GetByCat(int? categorieId)
    {
        var objets = new List<Objet>();

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        // Requete parametree : protege contre l'injection SQL (regle SEC-32).
        const string sql = @"
            SELECT id, nom, description, prix, photo, categorie_id, proprietaire_id
            FROM objet
            WHERE actif = true
              AND (@categorieId IS NULL OR categorie_id = @categorieId)
            ORDER BY nom;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("categorieId", (object?)categorieId ?? DBNull.Value);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            objets.Add(Read(reader));
        }

        return objets;
    }

    public async Task<Objet?> GetById(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT id, nom, description, prix, photo, categorie_id, proprietaire_id
            FROM objet
            WHERE id = @id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Read(reader) : null;
    }

    public async Task<int> Create(Objet objet)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            INSERT INTO objet (nom, description, prix, photo, categorie_id, proprietaire_id, actif)
            VALUES (@nom, @description, @prix, @photo, @categorieId, @proprietaireId, true)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("nom", objet.Nom);
        cmd.Parameters.AddWithValue("description", (object?)objet.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("prix", objet.Prix);
        cmd.Parameters.AddWithValue("photo", (object?)objet.Photo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("categorieId", objet.CategorieId);
        cmd.Parameters.AddWithValue("proprietaireId", objet.ProprietaireId);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    // TODO : ModifierAsync(Objet objet)
    // TODO : DesactiverAsync(int id)

    private static Objet Read(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("id")),
        Nom = r.GetString(r.GetOrdinal("nom")),
        Description = r.IsDBNull(r.GetOrdinal("description")) ? null : r.GetString(r.GetOrdinal("description")),
        Prix = r.GetDecimal(r.GetOrdinal("prix")),
        Photo = r.IsDBNull(r.GetOrdinal("photo")) ? null : r.GetString(r.GetOrdinal("photo")),
        CategorieId = r.GetInt32(r.GetOrdinal("categorie_id")),
        ProprietaireId = r.GetInt32(r.GetOrdinal("proprietaire_id"))
    };
}
