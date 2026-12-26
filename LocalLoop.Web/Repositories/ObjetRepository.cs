using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class ObjetRepository : IObjetRepository
{
    private readonly string _connectionString;

    private const string SelectBase = @"
        SELECT o.id, o.nom, o.description, o.prix, o.remise, o.dimension, o.poids, o.photo,
               o.date_debut, o.date_fin, o.actif, o.categorie_id, o.proprietaire_id,
               c.nom AS categorie_nom, u.prenom || ' ' || u.nom AS proprietaire_nom
        FROM objet o
        JOIN categorie c ON c.id = o.categorie_id
        JOIN utilisateur u ON u.id = o.proprietaire_id";

    public ObjetRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<ObjetDTO?> GetObjet(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand($"{SelectBase} WHERE o.id = @id;", conn);
        cmd.Parameters.AddWithValue("id", id);

        return (await ReadObjets(cmd)).FirstOrDefault();
    }

    public async Task<List<ObjetDTO>> GetObjetsByUser(int proprietaireId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(
            $"{SelectBase} WHERE o.proprietaire_id = @proprietaireId AND o.actif ORDER BY o.nom;", conn);
        cmd.Parameters.AddWithValue("proprietaireId", proprietaireId);

        return await ReadObjets(cmd);
    }

    public async Task<List<ObjetDTO>> SearchObjets(string nom, int categorieId)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string filtre = @"
            WHERE o.nom ILIKE '%' || @nom || '%'
              AND (@categorieId = 0 OR o.categorie_id = @categorieId)
              AND o.date_fin >= CURRENT_DATE
              AND o.actif
            ORDER BY o.nom;";

        await using var cmd = new NpgsqlCommand($"{SelectBase} {filtre}", conn);
        cmd.Parameters.AddWithValue("nom", nom);
        cmd.Parameters.AddWithValue("categorieId", categorieId);

        return await ReadObjets(cmd);
    }

    public async Task<int> CreateObjet(ObjetDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            INSERT INTO objet
                (nom, description, prix, remise, dimension, poids, photo,
                 date_debut, date_fin, categorie_id, proprietaire_id)
            VALUES
                (@nom, @description, @prix, @remise, @dimension, @poids, @photo,
                 @dateDebut, @dateFin, @categorieId, @proprietaireId)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        AddParameters(cmd, dto);
        cmd.Parameters.AddWithValue("proprietaireId", dto.ProprietaireId);

        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task UpdateObjet(ObjetDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            UPDATE objet
            SET nom = @nom, description = @description, prix = @prix,
                remise = @remise, dimension = @dimension, poids = @poids, photo = @photo,
                date_debut = @dateDebut, date_fin = @dateFin,
                categorie_id = @categorieId
            WHERE id = @id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        AddParameters(cmd, dto);
        cmd.Parameters.AddWithValue("id", dto.Id);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteObjet(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            UPDATE objet SET actif = FALSE WHERE id = @id;
            DELETE FROM panier_objet WHERE objet_id = @id;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private void AddParameters(NpgsqlCommand cmd, ObjetDTO dto)
    {
        cmd.Parameters.AddWithValue("nom", dto.Nom);
        cmd.Parameters.AddWithValue("description", dto.Description);
        cmd.Parameters.AddWithValue("prix", dto.Prix);
        cmd.Parameters.AddWithValue("remise", dto.Remise);
        cmd.Parameters.AddWithValue("dimension", dto.Dimension);
        cmd.Parameters.AddWithValue("poids", dto.Poids);
        cmd.Parameters.AddWithValue("photo", (object?)dto.Photo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("dateDebut", dto.DateDebut!.Value);
        cmd.Parameters.AddWithValue("dateFin", dto.DateFin!.Value);
        cmd.Parameters.AddWithValue("categorieId", dto.CategorieId);
    }

    private async Task<List<ObjetDTO>> ReadObjets(NpgsqlCommand cmd)
    {
        await using var reader = await cmd.ExecuteReaderAsync();

        var objets = new List<ObjetDTO>();
        while (await reader.ReadAsync())
            objets.Add(Parse(reader));

        return objets;
    }

    private ObjetDTO Parse(NpgsqlDataReader r)
    {
        var ordPhoto = r.GetOrdinal("photo");
        var categorieId = r.GetInt32(r.GetOrdinal("categorie_id"));

        return new ObjetDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            Nom = r.GetString(r.GetOrdinal("nom")),
            Description = r.GetString(r.GetOrdinal("description")),
            Prix = r.GetDecimal(r.GetOrdinal("prix")),
            Remise = r.GetInt32(r.GetOrdinal("remise")),
            Dimension = r.GetString(r.GetOrdinal("dimension")),
            Poids = r.GetDecimal(r.GetOrdinal("poids")),
            Photo = r.IsDBNull(ordPhoto) ? null : r.GetString(ordPhoto),
            DateDebut = r.GetFieldValue<DateOnly>(r.GetOrdinal("date_debut")),
            DateFin = r.GetFieldValue<DateOnly>(r.GetOrdinal("date_fin")),
            Actif = r.GetBoolean(r.GetOrdinal("actif")),
            CategorieId = categorieId,
            Categorie = new CategorieDTO
            {
                Id = categorieId,
                Nom = r.GetString(r.GetOrdinal("categorie_nom"))
            },
            ProprietaireId = r.GetInt32(r.GetOrdinal("proprietaire_id")),
            ProprietaireNom = r.GetString(r.GetOrdinal("proprietaire_nom"))
        };
    }
}
