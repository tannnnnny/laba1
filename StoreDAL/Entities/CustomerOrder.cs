namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Customer order in the store.
/// </summary>
[Table("customer_orders")]
public class CustomerOrder : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CustomerOrder"/> class.
    /// </summary>
    public CustomerOrder()
     : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomerOrder"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="operationTime">Operation time.</param>
    /// <param name="userId">User identifier.</param>
    /// <param name="orderStateId">Order state identifier.</param>
    public CustomerOrder(int id, string operationTime, int userId, int orderStateId)
        : base(id)
    {
        this.OperationTime = operationTime;
        this.UserId = userId;
        this.OrderStateId = orderStateId;
    }

    /// <summary>
    /// Gets or sets foreign key to <see cref="User"/>.
    /// </summary>
    [Column("customer_id")]
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets operation time as string.
    /// </summary>
    [Column("operation_time")]
    public string OperationTime { get; set; }

    /// <summary>
    /// Gets or sets foreign key to <see cref="OrderState"/>.
    /// </summary>
    [Column("order_state_id")]
    [ForeignKey(nameof(State))]
    public int OrderStateId { get; set; }

    /// <summary>
    /// Gets or sets user that created the order.
    /// </summary>
    [InverseProperty(nameof(Entities.User.Order))]
    public User User { get; set; }

    /// <summary>
    /// Gets or sets current state of the order.
    /// </summary>
    [InverseProperty(nameof(Entities.OrderState.Order))]
    public OrderState State { get; set; }

    /// <summary>
    /// Gets or sets collection of order details.
    /// </summary>
    [InverseProperty(nameof(OrderDetail.Order))]
    public virtual IList<OrderDetail> Details { get; set; }
}