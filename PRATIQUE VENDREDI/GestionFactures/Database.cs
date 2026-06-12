using Microsoft.Data.SqlClient;

namespace GestionFactures;

public class Database
{
    private const string MasterConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";

    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=GestionFacturesDB;Integrated Security=True;TrustServerCertificate=True;";

    public void InitialiserBaseDeDonnees()
    {
        CreerBaseDeDonneesSiNecessaire();
        CreerTableSiNecessaire();
    }

    private static void CreerBaseDeDonneesSiNecessaire()
    {
        using var connection = new SqlConnection(MasterConnectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'GestionFacturesDB')
            BEGIN
                CREATE DATABASE GestionFacturesDB;
            END
            """,
            connection);

        command.ExecuteNonQuery();
    }

    private static void CreerTableSiNecessaire()
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'Factures')
            BEGIN
                CREATE TABLE Factures (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Numero NVARCHAR(50) NOT NULL,
                    DateFacture DATE NOT NULL,
                    Montant DECIMAL(10,2) NOT NULL,
                    Devise NVARCHAR(20) NOT NULL,
                    DelaiPaiement NVARCHAR(50) NOT NULL,
                    MoyenPaiement NVARCHAR(50) NOT NULL,
                    Observation NVARCHAR(255) NULL
                );
            END
            """,
            connection);

        command.ExecuteNonQuery();
    }

    public List<Facture> ObtenirToutesLesFactures()
    {
        var factures = new List<Facture>();

        using var connection = new SqlConnection(ConnectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            SELECT Id, Numero, DateFacture, Montant, Devise, DelaiPaiement, MoyenPaiement, Observation
            FROM Factures
            ORDER BY DateFacture DESC, Id DESC
            """,
            connection);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            factures.Add(new Facture
            {
                Id = reader.GetInt32(0),
                Numero = reader.GetString(1),
                DateFacture = reader.GetDateTime(2),
                Montant = reader.GetDecimal(3),
                Devise = reader.GetString(4),
                DelaiPaiement = reader.GetString(5),
                MoyenPaiement = reader.GetString(6),
                Observation = reader.IsDBNull(7) ? string.Empty : reader.GetString(7)
            });
        }

        return factures;
    }

    public void AjouterFacture(Facture facture)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            INSERT INTO Factures (Numero, DateFacture, Montant, Devise, DelaiPaiement, MoyenPaiement, Observation)
            VALUES (@Numero, @DateFacture, @Montant, @Devise, @DelaiPaiement, @MoyenPaiement, @Observation)
            """,
            connection);

        AjouterParametresFacture(command, facture);
        command.ExecuteNonQuery();
    }

    public void ModifierFacture(Facture facture)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();

        using var command = new SqlCommand(
            """
            UPDATE Factures
            SET Numero = @Numero,
                DateFacture = @DateFacture,
                Montant = @Montant,
                Devise = @Devise,
                DelaiPaiement = @DelaiPaiement,
                MoyenPaiement = @MoyenPaiement,
                Observation = @Observation
            WHERE Id = @Id
            """,
            connection);

        command.Parameters.AddWithValue("@Id", facture.Id);
        AjouterParametresFacture(command, facture);
        command.ExecuteNonQuery();
    }

    public void SupprimerFacture(int id)
    {
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();

        using var command = new SqlCommand(
            "DELETE FROM Factures WHERE Id = @Id",
            connection);

        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static void AjouterParametresFacture(SqlCommand command, Facture facture)
    {
        command.Parameters.AddWithValue("@Numero", facture.Numero);
        command.Parameters.AddWithValue("@DateFacture", facture.DateFacture.Date);
        command.Parameters.AddWithValue("@Montant", facture.Montant);
        command.Parameters.AddWithValue("@Devise", facture.Devise);
        command.Parameters.AddWithValue("@DelaiPaiement", facture.DelaiPaiement);
        command.Parameters.AddWithValue("@MoyenPaiement", facture.MoyenPaiement);
        command.Parameters.AddWithValue("@Observation",
            string.IsNullOrWhiteSpace(facture.Observation) ? DBNull.Value : facture.Observation);
    }
}
