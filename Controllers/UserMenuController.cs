using ConsoleMenu;
using ConsoleMenu.Builder;
using StoreDAL.Data;
using StoreDAL.Data.InitDataFactory;
using StoreBLL.Services;
using StoreBLL.Models;

namespace ConsoleApp1;

public enum UserRoles
{
    Guest,
    Administrator,
    RegistredCustomer,
}

public static class UserMenuController
{
    private static readonly Dictionary<UserRoles, Menu> RolesToMenu;
    private static int userId;
    private static UserRoles userRole;
    private static StoreDbContext context;
    private static UserService userService;

    static UserMenuController()
    {
        userId = 0;
        userRole = UserRoles.Guest;
        RolesToMenu = new Dictionary<UserRoles, Menu>();
        var factory = new StoreDbFactory(new TestDataFactory());
        context = factory.CreateContext();
        userService = new UserService(context);
        RolesToMenu.Add(UserRoles.Guest, new GuestMainMenu().Create(context));
        RolesToMenu.Add(UserRoles.RegistredCustomer, new UserMainMenu().Create(context));
        RolesToMenu.Add(UserRoles.Administrator, new AdminMainMenu().Create(context));
    }

    public static StoreDbContext Context
    {
        get { return context; }
    }

    public static bool IsAdmin()
    {
        return userRole == UserRoles.Administrator;
    }

    public static int GetCurrentUserId()
    {
        return userId;
    }

    public static void Login()
    {
        Console.WriteLine("Login: ");
        var login = Console.ReadLine();
        Console.WriteLine("Password: ");
        var password = Console.ReadLine();
        var user = userService.Authenticate(login, password);
        if (user == null)
        {
            Console.WriteLine("Invalid login or password");
            return;
        }

        userId = user.Id;
        userRole = user.RoleId == 1 ? UserRoles.Administrator : UserRoles.RegistredCustomer;
        Console.WriteLine($"Logged in as {user.Login}");
    }

    public static void Logout()
    {
        userId = 0;
        userRole = UserRoles.Guest;
    }

    public static void Start()
    {
        ConsoleKey resKey;
        bool updateItems = true;
        do
        {
                resKey = RolesToMenu[userRole].RunOnce(ref updateItems);
        }
        while (resKey != ConsoleKey.Escape);
    }
}