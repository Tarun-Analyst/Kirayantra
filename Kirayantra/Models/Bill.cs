namespace Kirayantra.Models;

public record Bill(decimal Rent, decimal Extra, int Units,
                   decimal Power, decimal Paid)
{
    public decimal Total => Rent + Extra + Power;
    public decimal Due => Total - Paid;

    public static Bill For(Room room, RentSettings s)
    {
        if (room.Persons == 0) return new Bill(0, 0, 0, 0, 0);

        var extra = Math.Max(0, room.Persons - s.IncludedPersons);
        var units = room.CurrentReading - room.PreviousReading;

        return new Bill(room.BaseRent, extra * s.ExtraPersonCharge,
            units, units * s.UnitRate, room.Paid);
    }
}

public record RoomRow(Room Room, Bill Bill);