using System.ComponentModel.DataAnnotations;

namespace Kirayantra.Models;

public class Building
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    public string? OwnerName { get; set; }

    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "10 digit mobile number")]
    public string? OwnerPhone { get; set; }

    [Required, StringLength(100)]
    public string Street { get; set; } = "";   // house no. aur gali

    [Required, StringLength(100)]
    public string Area { get; set; } = "";

    [Required, StringLength(50)]
    public string City { get; set; } = "";

    [Required, StringLength(50)]
    public string State { get; set; } = "";

    [Required, RegularExpression(@"^[1-9]\d{5}$", ErrorMessage = "6 digit PIN code")]
    public string PinCode { get; set; } = "";

    public string? OwnerPhoto { get; set; }
    public string? BuildingPhoto { get; set; }

    // ek building ke kai rooms (1:N)
    public List<Room> Rooms { get; set; } = [];

    public string FullAddress => $"{Street}, {Area}, {City}, {State} {PinCode}";
}