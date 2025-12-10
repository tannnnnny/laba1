namespace StoreBLL.Models;

public class ProductModel : AbstractModel
{
    public ProductModel(int id, int titleId, int manufacturerId, string description, decimal unitPrice)
        : base(id)
    {
        this.TitleId = titleId;
        this.ManufacturerId = manufacturerId;
        this.Description = description;
        this.UnitPrice = unitPrice;
    }

    public int TitleId { get; set; }

    public int ManufacturerId { get; set; }

    public string Description { get; set; }

    public decimal UnitPrice { get; set; }
}


