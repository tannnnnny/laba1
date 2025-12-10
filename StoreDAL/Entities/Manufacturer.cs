namespace StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreDAL.Entities;

/// <summary>
/// Manufacturer of products.
/// </summary>
[Table("manufacturers")]
public class Manufacturer : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Manufacturer"/> class.
    /// </summary>
    public Manufacturer()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Manufacturer"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="name">Manufacturer name.</param>
    public Manufacturer(int id, string name)
        : base(id)
    {
        this.Name = name;
    }

    /// <summary>
    /// Gets or sets manufacturer name.
    /// </summary>
    [Column("manufacturer_name")]
    public string Name { get; set; }
}
