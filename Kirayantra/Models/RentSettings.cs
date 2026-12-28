namespace Kirayantra.Models;

public class RentSettings
{
    public int IncludedPersons { get; set; } = 2;
    public decimal ExtraPersonCharge { get; set; } = 700;
    public decimal UnitRate { get; set; } = 10;
    public decimal TobaccoFine { get; set; } = 500;
}