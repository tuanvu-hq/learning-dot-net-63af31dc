using System.ComponentModel.DataAnnotations;

namespace Entities;

/// <summary>
/// Represents the domain model for a country entity.
/// </summary>
public class Country
{
    /// <summary>
    /// Gets or sets the unique identifier for the country.
    /// </summary>
    [Key]
    public Guid CountryID { get; set; }

    /// <summary>
    /// Gets or sets the name of the country.
    /// </summary>
    public string? CountryName { get; set; }
}