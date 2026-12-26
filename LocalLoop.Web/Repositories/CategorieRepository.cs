using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class CategorieRepository : ICategorieRepository
{
    private readonly string _connectionString;

    public CategorieRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<List<CategorieDTO>> GetCategories()
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT id, nom FROM categorie ORDER BY nom;", conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        var categories = new List<CategorieDTO>();
        while (await reader.ReadAsync())
            categories.Add(Parse(reader));

        return categories;
    }

    public async Task<CategorieDTO?> GetCategorie(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT id, nom FROM categorie WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Parse(reader) : null;
    }

    public async Task<bool> IsUtilisee(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT 1 FROM objet WHERE categorie_id = @id LIMIT 1;", conn);
        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteScalarAsync() is not null;
    }

    public async Task<int> CreateCategorie(CategorieDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("INSERT INTO categorie (nom) VALUES (@nom) RETURNING id;", conn);
        cmd.Parameters.AddWithValue("nom", dto.Nom);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task DeleteCategorie(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("DELETE FROM categorie WHERE id = @id;", conn);
        cmd.Parameters.AddWithValue("id", id);

        await cmd.ExecuteNonQueryAsync();
    }

    private CategorieDTO Parse(NpgsqlDataReader r)
    {
        return new CategorieDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            Nom = r.GetString(r.GetOrdinal("nom"))
        };
    }
}
