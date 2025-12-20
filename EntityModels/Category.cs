using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QueryingWithLinq;

public partial class Category
{
    [Key] public int CategoryId { get; set; }

    [Column(TypeName = "nvarchar (15)")] public string CategoryName { get; set; } = null!;

    [Column(TypeName = "ntext")] public string? Description { get; set; }

    [Column(TypeName = "image")] public byte[]? Picture { get; set; }
}