namespace vanlife_backend.Api.Models;

public class Review : AuditableEntity
{
    public string Uuid { get; set; } = string.Empty;
    public string VanUuid { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public string? Comment { get; set; }
    public string ReviewerUuid { get; set; } = string.Empty;
    public string? RevieweeUuid { get; set; }
    public string? TransactionRef { get; set; }

    public Van Van { get; set; } = null!;
    public User Reviewer { get; set; } = null!;
    public User? Reviewee { get; set; }
    public Transaction? Transaction { get; set; }
}
