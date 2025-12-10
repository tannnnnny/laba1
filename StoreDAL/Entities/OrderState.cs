namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Represents possible state of customer order.
/// </summary>
[Table("order_states")]
public class OrderState : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderState"/> class.
    /// </summary>
    public OrderState()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderState"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="stateName">State display name.</param>
    public OrderState(int id, string stateName)
        : base(id)
    {
        this.StateName = stateName;
    }

    /// <summary>
    /// Gets or sets state display name.
    /// </summary>
    [Column("state_name")]
    public string StateName { get; set; }

    /// <summary>
    /// Gets or sets collection of orders that are currently in this state.
    /// </summary>
    [InverseProperty(nameof(CustomerOrder.State))]
    public virtual IList<CustomerOrder> Order { get; set; }
}
