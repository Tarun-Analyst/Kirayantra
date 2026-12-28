using System.ComponentModel.DataAnnotations;

namespace Kirayantra.Models;

public class Room : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(10)]
    public string Number { get; set; } = "";

    [Range(3500.0, 5000.0)]
    public decimal BaseRent { get; set; } = 3500;

    [Range(0, 6)]
    public int Persons { get; set; }

    public string? TenantName { get; set; }

    [RegularExpression(@"^[6-9]\d{9}$")]
    public string? Phone { get; set; }

    public string? TenantPhoto { get; set; }
    public string? RoomPhoto { get; set; }

    [Range(0, 1000000)]
    public int PreviousReading { get; set; }

    [Range(0, 1000000)]
    public int CurrentReading { get; set; }

    [Range(0.0, 1000000.0)]
    public decimal Paid { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (CurrentReading < PreviousReading)
            yield return new ValidationResult("Reading galat hai");

        if (Persons > 0 && (string.IsNullOrWhiteSpace(TenantName)
                            || string.IsNullOrWhiteSpace(Phone)))
            yield return new ValidationResult("Naam aur phone zaroori hai");
    }
}