using Kirayantra.Models;
using Kirayantra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kirayantra.Controllers;

public class RoomsController(DataStore store, PhotoStore photos) : Controller
{
    public IActionResult Form(int id)
    {
        var room = store.FindRoom(id);
        if (room is null) return NotFound();
        if (room.Persons == 0) room.Persons = 1;
        return View(room);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save(Room room,
        IFormFile? tenantPhoto, IFormFile? aadhaarPhoto)
    {
        var old = store.FindRoom(room.Id);
        if (old is null) return NotFound();

        room.BuildingId = old.BuildingId;
        room.TenantPhoto = old.TenantPhoto;
        room.AadhaarPhoto = old.AadhaarPhoto;

        if (room.Persons < 1)
            ModelState.AddModelError("", "Kam se kam 1 vyakti likhein");
        var error = photos.Check(tenantPhoto) ?? photos.Check(aadhaarPhoto);
        if (error is not null) ModelState.AddModelError("", error);
        if (!ModelState.IsValid) return View("Form", room);

        room.TenantPhoto = photos.Save(tenantPhoto, room.TenantPhoto);
        room.AadhaarPhoto = photos.Save(aadhaarPhoto, room.AadhaarPhoto);
        store.SaveRoom(room);
        return Back(room.BuildingId);
    }

    // kirayedaar chala gaya: room khaali karo
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Vacate(int id)
    {
        var room = store.FindRoom(id);
        if (room is null) return NotFound();

        photos.Delete(room.TenantPhoto);
        photos.Delete(room.AadhaarPhoto);
        room.TenantPhoto = room.AadhaarPhoto = null;
        room.TenantName = room.Phone = room.AadhaarLast4 = null;
        room.Persons = 0;
        room.Paid = 0;
        room.PreviousReading = room.CurrentReading; // meter aage badha
        store.SaveRoom(room);
        return Back(room.BuildingId);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var room = store.FindRoom(id);
        if (room is null) return NotFound();

        photos.Delete(room.TenantPhoto);
        photos.Delete(room.AadhaarPhoto);
        store.DeleteRoom(id);
        return Back(room.BuildingId);
    }

    private IActionResult Back(int buildingId) =>
        RedirectToAction("Details", "Building", new { id = buildingId });
}