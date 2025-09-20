using Microsoft.AspNetCore.Http;

namespace Petshop.BLL.ViewModels;

public class CategoryViewModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? ImageName { get; set; }
    public bool IsDeleted { get; set; }
}

public class CreateCategoryViewModel
{
    public string Name { get; set; } = null!;
    public IFormFile? ImageFile { get; set; }
}

public class UpdateCategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public IFormFile? ImageFile { get; set; }
    public string? CurrentImageName { get; set; }
    public bool IsDeleted { get; set; }
}