using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _101.Infrastructure.DesignPatterns.Repository;

public sealed class Company
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = "";

    public DateTime CreatedAtUtc { get; init; } = DateTime.Now;

    public List<CompanyAddress> Addresses { get; set; } = new List<CompanyAddress>();
}
