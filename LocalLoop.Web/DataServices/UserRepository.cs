using LocalLoop.Web.Models;
using Npgsql;

namespace LocalLoop.Web.DataServices;

/// <summary>
/// COUCHE 5 du schema, pour l'entite Utilisateur.
/// Meme patron que DS_Objet : a dupliquer pour chaque entite
/// (DS_Reservation, DS_Categorie, DS_Evaluation, DS_Signalement...).
/// </summary>
public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<Utilisateur?> GetByEmail(string email)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT id, email, mot_de_passe_hash, nom, prenom, langue, role
            FROM utilisateur
            WHERE email = @email;";

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new Utilisateur
        {
            Id = reader.GetInt32(0),
            Email = reader.GetString(1),
            MotDePasseHash = reader.GetString(2),
            Nom = reader.GetString(3),
            Prenom = reader.GetString(4),
            Langue = reader.GetString(5),
            Role = reader.GetString(6)
        };
    }

    // TODO : CreerAsync(Utilisateur u)
    // TODO : ModifierAsync(Utilisateur u)
}
