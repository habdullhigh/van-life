namespace vanlife_backend.Api.Models;

public class User : AuditableEntity
{
    public int Id { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Password { get; set; }
    public string Email { get; set; } = string.Empty;
    public UserType UserType { get; set; }

    public ICollection<Van> VansForSale { get; set; } = new List<Van>();
    public ICollection<Transaction> SellerTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> BuyerTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> SellerEmailTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> BuyerEmailTransactions { get; set; } = new List<Transaction>();
    public ICollection<Review> ReviewsWritten { get; set; } = new List<Review>();
    public ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
}
