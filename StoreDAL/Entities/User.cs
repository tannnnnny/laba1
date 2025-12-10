namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Application user.
/// </summary>
[Table("users")]
public class User : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="User"/> class.
    /// </summary>
    public User()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="User"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="name">First name.</param>
    /// <param name="lastName">Last name.</param>
    /// <param name="login">Login.</param>
    /// <param name="password">Password.</param>
    /// <param name="roleId">Role identifier.</param>
    public User(int id, string name, string lastName, string login, string password, int roleId)
        : base(id)
    {
        this.Name = name;
        this.LastName = lastName;
        this.Login = login;
        this.Password = password;
        this.RoleId = roleId;
    }

    /// <summary>
    /// Gets or sets first name.
    /// </summary>
    [Column("first_name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets last name.
    /// </summary>
    [Column("last_name")]
    public string LastName { get; set; }

    /// <summary>
    /// Gets or sets user login.
    /// </summary>
    [Column("login")]
    public string Login { get; set; }

    /// <summary>
    /// Gets or sets user password.
    /// </summary>
    [Column("Password")]
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets foreign key to <see cref="UserRole"/>.
    /// </summary>
    [Column("user_role_id")]
    [ForeignKey(nameof(Role))]
    public int RoleId { get; set; }

    /// <summary>
    /// Gets or sets user role.
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Gets or sets collection of orders created by this user.
    /// </summary>
    [InverseProperty(nameof(CustomerOrder.User))]
    public virtual IList<CustomerOrder> Order { get; set; }
}
