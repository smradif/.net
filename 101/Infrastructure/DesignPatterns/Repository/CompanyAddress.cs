namespace _101.Infrastructure.DesignPatterns.Repository;

public sealed class CompanyAddress
{
    public int Id { get; init; }

    public int CompanyId { get; init; }

    public string AddressLine1 { get; set; } = "";

    public string AddressLine2 { get; set; } = "";

    public string City { get; set; } = "";

    public string Country { get; set; } = "";
}
