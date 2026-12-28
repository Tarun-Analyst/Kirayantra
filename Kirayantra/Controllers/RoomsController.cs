using Kirayantra.Models;
using Kirayantra.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Kirayantra.Controllers;

public class RoomsController(DataStore store, PhotoStore photos,
    IOptions<RentSettings> options) : Controller
{
    public IActionResult Index()
    {
        var rows = store.All()
            .Select(r => new RoomRow(r, Bill.For(r, options.Value)))
            .ToList();
        return View(rows);
    }

    public IActionResult Form(int? id)
    {
        var room = id is null ? new Room() : store.Find(id.Value);
        return room is null ? NotFound() : View(room);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save(Room room,
        IFormFile? tenantPhoto, IFormFile? roomPhoto)
    {
        var old = store.Find(room.Id);
        room.TenantPhoto = old?.TenantPhoto;
        room.RoomPhoto = old?.RoomPhoto;

        var error = photos.Check(tenantPhoto) ?? photos.Check(roomPhoto);
        if (error is not null) ModelState.AddModelError("", error);
        if (!ModelState.IsValid) return View("Form", room);

        room.RoomPhoto = photos.Save(roomPhoto, room.RoomPhoto);
        if (room.Persons == 0)
        {
            photos.Delete(room.TenantPhoto);
            room.TenantPhoto = room.TenantName = room.Phone = null;
            room.Paid = 0;
        }
        else
        {
            room.TenantPhoto = photos.Save(tenantPhoto, room.TenantPhoto);
        }

        store.Save(room);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var room = store.Find(id);
        photos.Delete(room?.TenantPhoto);
        photos.Delete(room?.RoomPhoto);
        store.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}