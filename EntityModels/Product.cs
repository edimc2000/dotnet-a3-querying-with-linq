using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace QueryingWithLinq;

public partial class Product
{
    [Key] public int ProductId { get; set; }

    [Column(TypeName = "StringLength(40)")]
    public string ProductName { get; set; } = null!;
    public string? QuantityPerUnit { get; set; }

    [Column(TypeName = "INT")] 
    public int? SupplierId { get; set; }
    public int? CategoryId { get; set; }


    [Column(TypeName = "money")] 
    public double? UnitPrice { get; set; }

    [Column(TypeName = "smallint")] public short? UnitsInStock { get; set; }
    public short? UnitsOnOrder { get; set; }
    public short? ReorderLevel { get; set; }

    [Column(TypeName = "bit")] public bool Discontinued { get; set; }
}