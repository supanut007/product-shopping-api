using System.ComponentModel.DataAnnotations.Schema;

namespace MyApi.Data;

public partial class Product
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("stock")]
    public int? Stock { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}