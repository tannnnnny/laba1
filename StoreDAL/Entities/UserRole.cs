namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Role of application user.
/// </summary>
[Table("user_roles")]
public class UserRole : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserRole"/> class.
    /// </summary>
    public UserRole()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UserRole"/> class with specified values.
    /// </summary>
    /// <param name="id">Identifier.</param>
    /// <param name="roleName">Role name.</param>
    public UserRole(int id, string roleName)
        : base(id)
    {
        this.RoleName = roleName;
    }

    /// <summary>
    /// Gets or sets role name.
    /// </summary>
    [Column("user_role_name")]
    public string RoleName { get; set; }

    /// <summary>
    /// Gets or sets collection of users assigned to this role.
    /// </summary>
    [InverseProperty("Role")]
    public virtual IList<User> User { get; set; }
}
