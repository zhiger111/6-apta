using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _6_аптп.Data;
using _6_аптп.Models;

namespace _6_аптп.Controllers;

public class StudentsController(SchoolContext context, IWebHostEnvironment environment) : Controller
{
    private const int PageSize = 5;
    private const long MaxBytes = 2 * 1024 * 1024;

    public async Task<IActionResult> Index(string? searchString, int page = 1)
    {
        page = Math.Max(1, page);
        searchString = searchString?.Trim() ?? "";
        var query = context.Students.AsNoTracking().AsQueryable();
        int count;
        List<Student> students;
        if (string.IsNullOrWhiteSpace(searchString))
        {
            count = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
            page = Math.Min(page, totalPages);
            students = await query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
                .Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();
        }
        else
        {
            // SQLite's built-in case-insensitive matching handles ASCII only. Apply
            // invariant case-insensitive matching in .NET so Cyrillic names work too.
            var allStudents = await query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToListAsync();
            students = allStudents.Where(s =>
                    s.FirstName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    s.LastName.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    s.Specialty.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                .ToList();
            count = students.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
            page = Math.Min(page, totalPages);
            students = students.Skip((page - 1) * PageSize).Take(PageSize).ToList();
        }
        return View(new StudentListViewModel { Students = students, SearchString = searchString, Page = page, TotalCount = count });
    }

    public IActionResult Create() => View(new StudentFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        if (!await ValidatePhoto(model.Photo)) return View(model);
        if (!ModelState.IsValid) return View(model);
        var student = new Student { FirstName = model.FirstName.Trim(), LastName = model.LastName.Trim(), Specialty = model.Specialty.Trim(), Email = model.Email?.Trim() };
        student.ProfileImagePath = await SavePhoto(model.Photo);
        if (!ModelState.IsValid) { DeletePhoto(student.ProfileImagePath); return View(model); }
        context.Add(student);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            DeletePhoto(student.ProfileImagePath);
            ModelState.AddModelError(string.Empty, "Студентті сақтау мүмкін болмады. Қайта көріңіз.");
            return View(model);
        }
        TempData["Success"] = "Студент добавлен.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return student is null ? NotFound() : View(student);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var s = await context.Students.FindAsync(id);
        if (s is null) return NotFound();
        return View(new StudentFormViewModel { Id = s.Id, FirstName = s.FirstName, LastName = s.LastName, Specialty = s.Specialty, Email = s.Email, ProfileImagePath = s.ProfileImagePath });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        var student = await context.Students.FindAsync(id);
        if (student is null) return NotFound();
        if (!await ValidatePhoto(model.Photo)) return View(model);
        if (!ModelState.IsValid) return View(model);
        student.FirstName = model.FirstName.Trim(); student.LastName = model.LastName.Trim(); student.Specialty = model.Specialty.Trim(); student.Email = model.Email?.Trim();
        string? oldPhoto = null;
        string? newPhoto = null;
        if (model.Photo is not null)
        {
            oldPhoto = student.ProfileImagePath;
            newPhoto = await SavePhoto(model.Photo);
            student.ProfileImagePath = newPhoto;
            if (!ModelState.IsValid) { student.ProfileImagePath = oldPhoto; return View(model); }
            model.ProfileImagePath = newPhoto;
        }
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (newPhoto is not null) student.ProfileImagePath = oldPhoto;
            DeletePhoto(newPhoto);
            ModelState.AddModelError(string.Empty, "Өзгерістерді сақтау мүмкін болмады. Қайта көріңіз.");
            return View(model);
        }
        if (newPhoto is not null) DeletePhoto(oldPhoto);
        TempData["Success"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await context.Students.FindAsync(id);
        if (s is not null) { DeletePhoto(s.ProfileImagePath); context.Remove(s); await context.SaveChangesAsync(); TempData["Success"] = "Студент удалён."; }
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> ValidatePhoto(IFormFile? file)
    {
        if (file is null || file.Length == 0) return true;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length > MaxBytes) ModelState.AddModelError(nameof(StudentFormViewModel.Photo), "Файл должен быть не больше 2 МБ.");
        if (ext is not (".jpg" or ".jpeg" or ".png")) ModelState.AddModelError(nameof(StudentFormViewModel.Photo), "Разрешены только JPG и PNG.");
        var expectedMime = ext == ".png" ? "image/png" : "image/jpeg";
        if (!string.Equals(file.ContentType, expectedMime, StringComparison.OrdinalIgnoreCase)) ModelState.AddModelError(nameof(StudentFormViewModel.Photo), "Тип содержимого не совпадает с форматом файла.");
        if (file.Length > 0 && file.Length <= MaxBytes && ext is ".jpg" or ".jpeg" or ".png")
        {
            var header = new byte[8];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAsync(header);
            var jpg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            var png = read >= 8 && header.SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
            if (!(jpg && (ext == ".jpg" || ext == ".jpeg")) && !(png && ext == ".png")) ModelState.AddModelError(nameof(StudentFormViewModel.Photo), "Файл повреждён или его содержимое не является изображением.");
        }
        return ModelState.IsValid;
    }

    private async Task<string?> SavePhoto(IFormFile? file)
    {
        if (file is null || file.Length == 0) return null;
        try
        {
            var folder = Path.Combine(environment.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var name = $"{Guid.NewGuid():N}{ext}";
            await using var output = new FileStream(Path.Combine(folder, name), FileMode.CreateNew, FileAccess.Write);
            await file.CopyToAsync(output);
            return $"/uploads/{name}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ModelState.AddModelError(nameof(StudentFormViewModel.Photo), "Не удалось сохранить фотографию. Попробуйте ещё раз.");
            return null;
        }
    }

    private void DeletePhoto(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        var full = Path.Combine(environment.WebRootPath, "uploads", Path.GetFileName(path));
        if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
    }
}
