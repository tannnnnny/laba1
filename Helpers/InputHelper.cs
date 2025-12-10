namespace ConsoleApp.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Models;

internal static class InputHelper
{
    public static CategoryModel ReadCategoryiModel()
    {
        Console.WriteLine("Input Category Id");
        var id = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Category Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new CategoryModel(id, name);
    }

    public static ManufacturerModel ReadManufacturerModel()
    {
        Console.WriteLine("Input Manufacturer Id");
        var id = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Manufacturer Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new ManufacturerModel(id, name);
    }

    public static OrderStateModel ReadOrderStateModel()
    {
        Console.WriteLine("Input State Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input State Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new OrderStateModel(id, name);
    }

    public static UserRoleModel ReadUserRoleModel()
    {
        Console.WriteLine("Input User Role Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input User Role Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new UserRoleModel(id, name);
    }

    public static UserModel ReadUserRegistrationModel()
    {
        Console.WriteLine("Input first name");
        var name = Console.ReadLine();
        Console.WriteLine("Input last name");
        var lastName = Console.ReadLine();
        Console.WriteLine("Input login");
        var login = Console.ReadLine();
        Console.WriteLine("Input password");
        var password = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(lastName);
        ArgumentNullException.ThrowIfNull(login);
        ArgumentNullException.ThrowIfNull(password);
        return new UserModel(0, name, lastName, login, password, 2);
    }
}
