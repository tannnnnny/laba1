namespace StoreDAL.Entities;
using StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Category of products in the store.
/// </summary>
[Table("categories")]
public class Category : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Category"/> class.
    /// </summary>
    public Category()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Category"/> class with specified identifier and name.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="name">Category name.</param>
    public Category(int id, string name)
        : base(id)
    {
        this.Name = name;
    }

    /// <summary>
    /// Gets or sets category name.
    /// </summary>
    [Column("category_name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets collection of product titles that belong to this category.
    /// </summary>
    [InverseProperty(nameof(ProductTitle.Category))]
    public virtual IList<ProductTitle> Titles { get; set; }
}
