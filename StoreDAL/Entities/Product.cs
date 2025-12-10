namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Concrete product in the store.
/// </summary>
[Table("products")]
public class Product : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Product"/> class.
    /// </summary>
    public Product()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Product"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="titleId">Product title identifier.</param>
    /// <param name="manufacturerId">Manufacturer identifier.</param>
    /// <param name="description">Text description.</param>
    /// <param name="price">Unit price.</param>
    public Product(int id, int titleId, int manufacturerId, string description, decimal price)
        : base(id)
    {
        this.TitleId = titleId;
        this.ManufacturerId = manufacturerId;
        this.Description = description;
        this.UnitPrice = price;
    }

    /// <summary>
    /// Gets or sets foreign key to <see cref="ProductTitle"/>.
    /// </summary>
    [Column("product_title_id")]
    [ForeignKey(nameof(Title))]
    public int TitleId { get; set; }

    /// <summary>
    /// Gets or sets foreign key to <see cref="Manufacturer"/>.
    /// </summary>
    [Column("manufacturer_id")]
    [ForeignKey(nameof(Manufacturer))]
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Gets or sets product unit price.
    /// </summary>
    [Column("unit_price")]
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets additional description (stored as comment in database).
    /// </summary>
    [Column("comment")]
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets product title.
    /// </summary>
    [InverseProperty(nameof(ProductTitle.Products))]
    public ProductTitle Title { get; set; }

    /// <summary>
    /// Gets or sets manufacturer of the product.
    /// </summary>
    public Manufacturer Manufacturer { get; set; }

    /// <summary>
    /// Gets or sets order details where this product is used.
    /// </summary>
    [InverseProperty(nameof(OrderDetail.Product))]
    public virtual IList<OrderDetail> OrderDetails { get; set; }
}