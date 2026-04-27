using vanlife_backend.Api.Services.Interfaces;

namespace vanlife_backend.Api.Services;

public class CurrentUserContext : ICurrentUserContext
{
    private const string SeedSellerUuid = "9d5f6f2d-a4e7-4a45-b576-df8184fe2d10";

    public string GetSellerUuid() => SeedSellerUuid;
}
