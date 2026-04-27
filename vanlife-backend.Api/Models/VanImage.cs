namespace vanlife_backend.Api.Models;

public class VanImage : AuditableEntity
{
    public int Id { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public string VanUuid { get; set; } = string.Empty;

    public Van Van { get; set; } = null!;
}
