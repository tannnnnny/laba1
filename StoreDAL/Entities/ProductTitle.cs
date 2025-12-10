namespace StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Product title that groups concrete products by name and category.
/// </summary>
[Table("product_titles")]
public class ProductTitle : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductTitle"/> class.
    /// </summary>
    public ProductTitle()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductTitle"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="title">Display title.</param>
    /// <param name="categoryId">Identifier of category.</param>
    public ProductTitle(int id, string title, int categoryId)
        : base(id)
    {
        this.Title = title;
        this.CategoryId = categoryId;
    }

    /// <summary>
    /// Gets or sets product title value.
    /// </summary>
    [Column("product_title")]
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets foreign key to <see cref="Category"/>.
    /// </summary>
    [Column("category_id")]
    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets category to which this title belongs.
    /// </summary>
    [InverseProperty(nameof(Entities.Category.Titles))]
    public Category Category { get; set; }

    /// <summary>
    /// Gets or sets collection of products that have this title.
    /// </summary>
    [InverseProperty(nameof(Product.Title))]
    public virtual IList<Product> Products { get; set; }
}
