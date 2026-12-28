using Kirayantra.Models;
using Kirayantra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kirayantra.Controllers;

public class BuildingController(DataStore store, PhotoStore photos)
    : Controller
{
    public IActionResult Index() => View(store.GetBuilding());

    public IActionResult Edit() => View(store.GetBuilding());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Building building,
        IFormFile? ownerPhoto, IFormFile? buildingPhoto)
    {
        var old = store.GetBuilding();
        building.OwnerPhoto = old.OwnerPhoto;
        building.BuildingPhoto = old.BuildingPhoto;

        var error = photos.Check(ownerPhoto) ?? photos.Check(buildingPhoto);
        if (error is not null) ModelState.AddModelError("", error);
        if (!ModelState.IsValid) return View(building);

        building.OwnerPhoto = photos.Save(ownerPhoto, building.OwnerPhoto);
        building.BuildingPhoto =
            photos.Save(buildingPhoto, building.BuildingPhoto);
        store.SaveBuilding(building);
        return RedirectToAction(nameof(Index));
    }
}