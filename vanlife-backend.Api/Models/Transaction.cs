namespace vanlife_backend.Api.Models;

public class Transaction : AuditableEntity
{
    public string Uuid { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string SellerUuid { get; set; } = string.Empty;
    public string BuyerUuid { get; set; } = string.Empty;
    public string SellerEmail { get; set; } = string.Empty;
    public string BuyerEmail { get; set; } = string.Empty;

    public User Seller { get; set; } = null!;
    public User Buyer { get; set; } = null!;
    public User SellerByEmail { get; set; } = null!;
    public User BuyerByEmail { get; set; } = null!;
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
