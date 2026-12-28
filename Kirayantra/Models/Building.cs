using System.ComponentModel.DataAnnotations;

namespace Kirayantra.Models;

public class Building
{
    [Required, StringLength(60)]
    public string Name { get; set; } = "Meri Building";

    public string? OwnerName { get; set; }

    [RegularExpression(@"^[6-9]\d{9}$")]
    public string? OwnerPhone { get; set; }

    [Required, StringLength(200)]
    public string Address { get; set; } = "Connaught Place, New Delhi";

    [Range(-90.0, 90.0)]
    public double? Latitude { get; set; }

    [Range(-180.0, 180.0)]
    public double? Longitude { get; set; }

    public string? OwnerPhoto { get; set; }
    public string? BuildingPhoto { get; set; }

    public string MapQuery => Latitude is null || Longitude is null
        ? Address
        : FormattableString.Invariant($"{Latitude},{Longitude}");
}