using System.Text.Json;
using Kirayantra.Models;

namespace Kirayantra.Services;

public class AppData
{
    public Building Building { get; set; } = new();
    public List<Room> Rooms { get; set; } = [];
    public int NextId { get; set; } = 1;
}

public class DataStore
{
    private readonly string path;
    private readonly AppData data;
    private readonly Lock gate = new();

    public DataStore(IWebHostEnvironment env)
    {
        var folder = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(folder);
        path = Path.Combine(folder, "data.json");
        data = File.Exists(path)
            ? JsonSerializer.Deserialize<AppData>(File.ReadAllText(path)) ?? new()
            : new();
    }

    private void Write() =>
        File.WriteAllText(path, JsonSerializer.Serialize(data));

    public Building GetBuilding() { lock (gate) return data.Building; }

    public void SaveBuilding(Building building)
    {
        lock (gate) { data.Building = building; Write(); }
    }

    public List<Room> All()
    {
        lock (gate) return data.Rooms.OrderBy(r => r.Number).ToList();
    }

    public Room? Find(int id)
    {
        lock (gate) return data.Rooms.FirstOrDefault(r => r.Id == id);
    }

    public void Save(Room room)
    {
        lock (gate)
        {
            var index = data.Rooms.FindIndex(r => r.Id == room.Id);
            if (index >= 0) data.Rooms[index] = room;
            else
            {
                room.Id = data.NextId++;
                data.Rooms.Add(room);
            }
            Write();
        }
    }

    public void Delete(int id)
    {
        lock (gate) { data.Rooms.RemoveAll(r => r.Id == id); Write(); }
    }
}
