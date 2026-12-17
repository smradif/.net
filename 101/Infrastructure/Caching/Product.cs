using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _101.Infrastructure.Caching;

public sealed class Product
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = "";

    public DateTime CreatedAtUtc { get; init; } = DateTime.Now;

    public decimal Price { get; set; }
    public int Stock { get; set; }

}
