using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Entities;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public virtual DbSet<Country> Countries { get; set; }
    public virtual DbSet<Person> Persons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>().ToTable("Countries");
        modelBuilder.Entity<Person>().ToTable("Persons");

        FluentAPI(modelBuilder);
        SeedDB(modelBuilder);
    }

    public List<Person> SP_GetAllPersons()
    {
        return [.. Persons.FromSqlRaw("EXECUTE [dbo].[GetAllPersons]")];
    }

    public int SP_InsertPerson(Person person)
    {
        SqlParameter[] parameters = [
            new("@PersonID", person.PersonID),
            new("@PersonName", person.PersonName ?? (object)DBNull.Value),
            new("@Email", person.Email ?? (object)DBNull.Value),
            new("@DateOfBirth", person.DateOfBirth ?? (object)DBNull.Value),
            new("@Gender", person.Gender ?? (object)DBNull.Value),
            new("@CountryID", person.CountryID ?? (object)DBNull.Value),
            new("@Address", person.Address ?? (object)DBNull.Value),
            new("@ReceiveNewsLetters", person.ReceiveNewsLetters)
        ];

        return Database.ExecuteSqlRaw(
            "EXECUTE [dbo].[InsertPersons] @PersonID, @PersonName, @Email, @DateOfBirth, @Gender, @CountryID, @Address, @ReceiveNewsLetters",
            parameters
        );
    }

    private static void SeedDB(ModelBuilder modelBuilder)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        SeedData<Country>(modelBuilder, Path.Combine(baseDir, "Assets", "countries.json"));
        SeedData<Person>(modelBuilder, Path.Combine(baseDir, "Assets", "persons.json"));
    }

    private static void SeedData<T>(ModelBuilder modelBuilder, string path) where T : class
    {
        try
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"[Seed Warning] File not found: {path}");

                return;
            }

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return;

            List<T>? data = System.Text.Json.JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);

            if (data != null && data.Count != 0)
            {
                modelBuilder.Entity<T>().HasData(data);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Seed Error] Failed to seed {typeof(T).Name}: {ex.Message}");
        }
    }

    private static void FluentAPI(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>().Property(temp => temp.TIN)
        .HasColumnName("TaxIdentificationNumber")
        .HasColumnType("varchar(10)")
        .HasDefaultValue("ABCD123456");

        modelBuilder.Entity<Person>()
        .ToTable(t => t.HasCheckConstraint("CHK_TaxIdentificationNumber", "LEN([TaxIdentificationNumber]) = 10"));
    }
}
