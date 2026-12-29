using Kirayantra.Models;
using Kirayantra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kirayantra.Controllers;

public class BuildingController(DataStore store, PhotoStore photos)
    : Controller
{
    // dashboard: saari buildings
    public IActionResult Index() => View(store.Buildings());

    // ek building ke rooms
    public IActionResult Details(int id)
    {
        var building = store.FindBuilding(id);
        return building is null ? NotFound() : View(building);
    }

    public IActionResult Form(int? id)
    {
        var building = id is null ? new Building()
                                  : store.FindBuilding(id.Value);
        return building is null ? NotFound() : View(building);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save(Building building, int newRooms, decimal rent,
        IFormFile? ownerPhoto, IFormFile? buildingPhoto)
    {
        var old = store.FindBuilding(building.Id);
        building.OwnerPhoto = old?.OwnerPhoto;
        building.BuildingPhoto = old?.BuildingPhoto;
        building.Rooms = [];

        if (newRooms < 0 || newRooms > 500)
            ModelState.AddModelError("", "Rooms 0 se 500 ke beech");
        if (newRooms > 0 && (rent < 3500 || rent > 5000))
            ModelState.AddModelError("", "Rent 3500 se 5000 ke beech");

        var error = photos.Check(ownerPhoto) ?? photos.Check(buildingPhoto);
        if (error is not null) ModelState.AddModelError("", error);
        if (!ModelState.IsValid) return View("Form", building);

        building.OwnerPhoto = photos.Save(ownerPhoto, building.OwnerPhoto);
        building.BuildingPhoto =
            photos.Save(buildingPhoto, building.BuildingPhoto);
        store.SaveBuilding(building, newRooms, rent);
        return RedirectToAction(nameof(Details), new { id = building.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var building = store.FindBuilding(id);
        if (building is null) return NotFound();

        foreach (var room in building.Rooms)
        {
            photos.Delete(room.TenantPhoto);
            photos.Delete(room.AadhaarPhoto);
        }
        photos.Delete(building.OwnerPhoto);
        photos.Delete(building.BuildingPhoto);
        store.DeleteBuilding(id);
        return RedirectToAction(nameof(Index));
    }
}