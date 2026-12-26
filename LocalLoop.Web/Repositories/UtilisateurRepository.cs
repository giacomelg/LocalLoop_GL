using LocalLoop.Web.DTO;
using LocalLoop.Web.Repositories.Interface;
using Npgsql;

namespace LocalLoop.Web.Repositories;

public class UtilisateurRepository : IUtilisateurRepository
{
    private readonly string _connectionString;

    private const string SelectBase = @"
        SELECT u.id, u.email, u.mot_de_passe_hash, u.nom, u.prenom,
               u.date_de_naissance, u.langue, u.role, u.actif, u.date_inscription,
               u.adresse_id,
               a.rue, a.numero_de_maison, a.code_postal, a.ville, a.pays
        FROM utilisateur u
        LEFT JOIN adresse a ON a.id = u.adresse_id";

    public UtilisateurRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("LocalLoop")
            ?? throw new InvalidOperationException("Chaine de connexion 'LocalLoop' absente.");
    }

    public async Task<UtilisateurDTO?> GetUser(int id)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand($"{SelectBase} WHERE u.id = @id;", conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Parse(reader) : null;
    }

    public async Task<UtilisateurDTO?> GetUserByEmail(string email)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand($"{SelectBase} WHERE u.email = @email;", conn);
        cmd.Parameters.AddWithValue("email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Parse(reader) : null;
    }

    public async Task<bool> EmailExists(string email)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand(
            "SELECT 1 FROM utilisateur WHERE email = @email LIMIT 1;", conn);
        cmd.Parameters.AddWithValue("email", email);

        return await cmd.ExecuteScalarAsync() is not null;
    }

    public async Task<int> CreateUser(UtilisateurDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        int? adresseId = dto.Adresse is null
            ? null
            : await CreateAdresse(dto.Adresse, conn, transaction);

        const string sqlUtilisateur = @"
            INSERT INTO utilisateur
                (email, mot_de_passe_hash, nom, prenom, date_de_naissance,
                 langue, role, actif, date_inscription, adresse_id)
            VALUES
                (@email, @hash, @nom, @prenom, @naissance,
                 @langue, @role, @actif, @inscription, @adresseId)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sqlUtilisateur, conn, transaction);
        cmd.Parameters.AddWithValue("email", dto.Email);
        cmd.Parameters.AddWithValue("hash", dto.MotDePasseHash);
        cmd.Parameters.AddWithValue("nom", dto.Nom);
        cmd.Parameters.AddWithValue("prenom", dto.Prenom);
        cmd.Parameters.AddWithValue("naissance", (object?)dto.DateDeNaissance ?? DBNull.Value);
        cmd.Parameters.AddWithValue("langue", dto.Langue);
        cmd.Parameters.AddWithValue("role", dto.Role);
        cmd.Parameters.AddWithValue("actif", dto.Actif);
        cmd.Parameters.AddWithValue("inscription", dto.DateInscription);
        cmd.Parameters.AddWithValue("adresseId", (object?)adresseId ?? DBNull.Value);

        var id = (int)(await cmd.ExecuteScalarAsync())!;

        await transaction.CommitAsync();
        return id;
    }

    public async Task UpdateUser(UtilisateurDTO dto)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await using var transaction = await conn.BeginTransactionAsync();

        var ancienneAdresseId = dto.AdresseId;

        dto.AdresseId = dto.Adresse is null
            ? null
            : await CreateAdresse(dto.Adresse, conn, transaction);

        const string sql = @"
            UPDATE utilisateur
            SET email = @email, nom = @nom, prenom = @prenom,
                date_de_naissance = @naissance, langue = @langue,
                adresse_id = @adresseId
            WHERE id = @id;";

        await using var cmd = new NpgsqlCommand(sql, conn, transaction);
        cmd.Parameters.AddWithValue("id", dto.Id);
        cmd.Parameters.AddWithValue("email", dto.Email);
        cmd.Parameters.AddWithValue("nom", dto.Nom);
        cmd.Parameters.AddWithValue("prenom", dto.Prenom);
        cmd.Parameters.AddWithValue("naissance", (object?)dto.DateDeNaissance ?? DBNull.Value);
        cmd.Parameters.AddWithValue("langue", dto.Langue);
        cmd.Parameters.AddWithValue("adresseId", (object?)dto.AdresseId ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync();

        if (ancienneAdresseId is not null)
            await DeleteAdresse(ancienneAdresseId.Value, conn, transaction);

        await transaction.CommitAsync();
    }

    private async Task<int> CreateAdresse(AdresseDTO dto, NpgsqlConnection conn, NpgsqlTransaction transaction)
    {
        const string sql = @"
            INSERT INTO adresse (rue, numero_de_maison, code_postal, ville, pays)
            VALUES (@rue, @numero, @cp, @ville, @pays)
            RETURNING id;";

        await using var cmd = new NpgsqlCommand(sql, conn, transaction);
        cmd.Parameters.AddWithValue("rue", dto.Rue);
        cmd.Parameters.AddWithValue("numero", dto.NumeroDeMaison);
        cmd.Parameters.AddWithValue("cp", dto.CodePostal);
        cmd.Parameters.AddWithValue("ville", dto.Ville);
        cmd.Parameters.AddWithValue("pays", dto.Pays);

        dto.Id = (int)(await cmd.ExecuteScalarAsync())!;
        return dto.Id;
    }

    private async Task DeleteAdresse(int id, NpgsqlConnection conn, NpgsqlTransaction transaction)
    {
        await using var cmd = new NpgsqlCommand("DELETE FROM adresse WHERE id = @id;", conn, transaction);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private UtilisateurDTO Parse(NpgsqlDataReader r)
    {
        var dto = new UtilisateurDTO
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            Email = r.GetString(r.GetOrdinal("email")),
            MotDePasseHash = r.GetString(r.GetOrdinal("mot_de_passe_hash")),
            Nom = r.GetString(r.GetOrdinal("nom")),
            Prenom = r.GetString(r.GetOrdinal("prenom")),
            Langue = r.GetString(r.GetOrdinal("langue")),
            Role = r.GetString(r.GetOrdinal("role")),
            Actif = r.GetBoolean(r.GetOrdinal("actif")),
            DateInscription = r.GetDateTime(r.GetOrdinal("date_inscription"))
        };

        var ordNaissance = r.GetOrdinal("date_de_naissance");
        if (!r.IsDBNull(ordNaissance))
            dto.DateDeNaissance = DateOnly.FromDateTime(r.GetDateTime(ordNaissance));

        var ordAdresse = r.GetOrdinal("adresse_id");
        if (!r.IsDBNull(ordAdresse))
        {
            dto.AdresseId = r.GetInt32(ordAdresse);
            dto.Adresse = new AdresseDTO
            {
                Id = dto.AdresseId.Value,
                Rue = r.GetString(r.GetOrdinal("rue")),
                NumeroDeMaison = r.GetString(r.GetOrdinal("numero_de_maison")),
                CodePostal = r.GetString(r.GetOrdinal("code_postal")),
                Ville = r.GetString(r.GetOrdinal("ville")),
                Pays = r.GetString(r.GetOrdinal("pays"))
            };
        }

        return dto;
    }
}
