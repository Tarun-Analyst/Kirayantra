using System.ComponentModel.DataAnnotations;

namespace Kirayantra.Models;

public class Room : IValidatableObject
{
    public int Id { get; set; }

    public int BuildingId { get; set; }        // room kis building ka hai
    public Building? Building { get; set; }

    [Required, StringLength(10)]
    public string Number { get; set; } = "";

    [Range(3500.0, 5000.0)]
    public decimal BaseRent { get; set; } = 3500;

    [Range(0, 6)]
    public int Persons { get; set; }           // 0 = khaali

    public string? TenantName { get; set; }

    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "10 digit mobile number")]
    public string? Phone { get; set; }

    // poora Aadhaar number save nahi karte
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Sirf aakhri 4 digit")]
    public string? AadhaarLast4 { get; set; }

    public string? AadhaarPhoto { get; set; }
    public string? TenantPhoto { get; set; }

    [Range(0, 1000000)]
    public int PreviousReading { get; set; }

    [Range(0, 1000000)]
    public int CurrentReading { get; set; }

    [Range(0.0, 1000000.0)]
    public decimal Paid { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (CurrentReading < PreviousReading)
            yield return new ValidationResult(
                "Current reading pichli se kam nahi ho sakti");

        if (Persons > 0 && (string.IsNullOrWhiteSpace(TenantName)
                            || string.IsNullOrWhiteSpace(Phone)))
            yield return new ValidationResult("Naam aur phone zaroori hai");
    }
}