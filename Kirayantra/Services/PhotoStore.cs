namespace Kirayantra.Services;

public class PhotoStore
{
    private readonly string folder;

    public PhotoStore(IWebHostEnvironment env)
    {
        folder = Path.Combine(env.ContentRootPath, "App_Data", "photos");
        Directory.CreateDirectory(folder);
    }

    public string? Check(IFormFile? file)
    {
        if (file is null) return null;
        if (file.Length > 5 * 1024 * 1024) return "Photo 5 MB se chhoti ho";

        using var stream = file.OpenReadStream();
        var first = stream.ReadByte();
        var second = stream.ReadByte();
        var jpg = first == 0xFF && second == 0xD8;
        var png = first == 0x89 && second == 0x50;
        return jpg || png ? null : "Sirf JPG ya PNG photo";
    }

    public string? Save(IFormFile? file, string? old)
    {
        if (file is null) return old;

        using var source = file.OpenReadStream();
        var ext = source.ReadByte() == 0xFF ? ".jpg" : ".png";
        source.Position = 0;
        var name = Guid.NewGuid().ToString("N") + ext;

        using (var target = File.Create(Path.Combine(folder, name)))
        {
            source.CopyTo(target);
        }
        Delete(old);
        return name;
    }

    public void Delete(string? name)
    {
        var path = PathOf(name);
        if (path is not null) File.Delete(path);
    }

    public string? PathOf(string? name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        var path = Path.Combine(folder, Path.GetFileName(name));
        return File.Exists(path) ? path : null;
    }
}