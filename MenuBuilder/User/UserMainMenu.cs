using ConsoleApp1;
using ConsoleApp.Controllers;
using ConsoleApp.Services;
using StoreDAL.Data;

namespace ConsoleMenu.Builder;

public class UserMainMenu : AbstractMenuCreator
{
    public override (ConsoleKey id, string caption, Action action)[] GetMenuItems(StoreDbContext context)
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                (ConsoleKey.F1, "Logout", UserMenuController.Logout),
                (ConsoleKey.F2, "Show product list", ProductController.ShowAllProducts),
                (ConsoleKey.F3, "Show order list", ShopController.ShowAllOrders),
                (ConsoleKey.F4, "Cancel order", ShopController.CancelOrder),
                (ConsoleKey.F5, "Confirm order delivery", ShopController.ConfirmOrderDelivery),
            };
        return array;
    }
}