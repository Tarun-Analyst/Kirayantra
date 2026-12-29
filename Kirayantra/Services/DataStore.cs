using Kirayantra.Models;
using Microsoft.EntityFrameworkCore;

namespace Kirayantra.Services;

public class DataStore(AppDbContext db)
{
    public List<Building> Buildings() =>
        db.Buildings.Include(b => b.Rooms).AsNoTracking()
          .OrderBy(b => b.Name).ToList();

    public Building? FindBuilding(int id) =>
        db.Buildings.Include(b => b.Rooms).AsNoTracking()
          .FirstOrDefault(b => b.Id == id);

    // header me owner dikhane ke liye
    public Building? Owner() =>
        db.Buildings.AsNoTracking().OrderBy(b => b.Id).FirstOrDefault();

    // building save karo aur naye rooms apne aap banao
    public void SaveBuilding(Building building, int newRooms, decimal rent)
    {
        var last = db.Rooms.Where(r => r.BuildingId == building.Id)
            .Select(r => r.Number).ToList()
            .Select(n => int.TryParse(n, out var x) ? x : 0)
            .DefaultIfEmpty(0).Max();

        for (var i = 1; i <= newRooms; i++)
            building.Rooms.Add(new Room
            {
                Number = (last + i).ToString(),
                BaseRent = rent
            });

        db.Buildings.Update(building);
        db.SaveChanges();
    }

    public void DeleteBuilding(int id) =>
        db.Buildings.Where(b => b.Id == id).ExecuteDelete();

    public Room? FindRoom(int id) =>
        db.Rooms.AsNoTracking().FirstOrDefault(r => r.Id == id);

    public void SaveRoom(Room room)
    {
        db.Rooms.Update(room);
        db.SaveChanges();
    }

    public void DeleteRoom(int id) =>
        db.Rooms.Where(r => r.Id == id).ExecuteDelete();
}