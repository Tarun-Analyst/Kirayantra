using Kirayantra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kirayantra.Controllers;

public class PhotosController(PhotoStore photos) : Controller
{
    [Route("photos/{name}")]
    public IActionResult Get(string name)
    {
        var path = photos.PathOf(name);
        if (path is null) return NotFound();
        var type = path.EndsWith(".png") ? "image/png" : "image/jpeg";
        return PhysicalFile(path, type);
    }
}