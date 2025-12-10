namespace StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Details of a particular customer order.
/// </summary>
[Table("customer_order_details")]
public class OrderDetail : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderDetail"/> class.
    /// </summary>
    public OrderDetail()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderDetail"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="productId">Product identifier.</param>
    /// <param name="price">Item price.</param>
    /// <param name="amount">Item amount.</param>
    public OrderDetail(int id, int orderId, int productId, decimal price, int amount)
        : base(id)
    {
        this.OrderId = orderId;
        this.ProductId = productId;
        this.Price = price;
        this.ProductAmount = amount;
    }

    /// <summary>
    /// Gets or sets foreign key to <see cref="CustomerOrder"/>.
    /// </summary>
    [Column("customer_order_id")]
    [ForeignKey(nameof(Order))]
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets foreign key to <see cref="Product"/>.
    /// </summary>
    [Column("product_id")]
    [ForeignKey(nameof(Product))]
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets product price in the order.
    /// </summary>
    [Column("price")]
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets ordered amount of product.
    /// </summary>
    [Column("product_amount")]
    public int ProductAmount { get; set; }

    /// <summary>
    /// Gets or sets related order.
    /// </summary>
    [InverseProperty(nameof(CustomerOrder.Details))]
    public CustomerOrder Order { get; set; }

    /// <summary>
    /// Gets or sets related product.
    /// </summary>
    [InverseProperty(nameof(Entities.Product.OrderDetails))]
    public Product Product { get; set; }
}
