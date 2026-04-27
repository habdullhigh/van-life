namespace vanlife_backend.Api.Models;

public class Van : AuditableEntity
{
    public int Id { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "general";
    public decimal PricePerDay { get; set; }
    public string SellerUuid { get; set; } = string.Empty;
    public bool IsVisible { get; set; }

    public User Seller { get; set; } = null!;
    public ICollection<VanImage> Images { get; set; } = new List<VanImage>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
