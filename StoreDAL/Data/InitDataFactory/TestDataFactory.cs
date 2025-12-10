namespace StoreDAL.Data.InitDataFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreDAL.Entities;

public class TestDataFactory : AbstractDataFactory
{
    public override Category[] GetCategoryData()
    {
        return new[]
        {
            new Category(1, "fruits"),
            new Category(2, "water"),
            new Category(3, "vegetables"),
            new Category(4, "seafood"),
            new Category(5, "meet"),
            new Category(6, "grocery"),
            new Category(7, "milk food"),
            new Category(8, "smartphones"),
            new Category(9, "laptop"),
            new Category(10, "photocameras"),
            new Category(11, "kitchen accesories"),
            new Category(12, "spices"),
            new Category(13, "Juice"),
            new Category(14, "alcohol drinks"),
        };
    }

    public override CustomerOrder[] GetCustomerOrderData()
    {
        // Orders created by test users with different states.
        return new[]
        {
            new CustomerOrder(1, "2025-01-01", 2, 1), // John, New Order
            new CustomerOrder(2, "2025-01-02", 2, 4), // John, Confirmed
            new CustomerOrder(3, "2025-01-03", 3, 7), // Jane, Delivered to client
        };
    }

    public override Manufacturer[] GetManufacturerData()
    {
        return new[]
        {
            new Manufacturer(1, "Fresh Farm"),
            new Manufacturer(2, "Ocean Foods"),
            new Manufacturer(3, "Tech Corp"),
            new Manufacturer(4, "Daily Dairy"),
        };
    }

    public override OrderDetail[] GetOrderDetailData()
    {
        return new[]
        {
            // Order 1 details
            new OrderDetail(1, 1, 1, 10.11m, 5),
            new OrderDetail(2, 1, 2, 5.05m, 3),

            // Order 2 details
            new OrderDetail(3, 2, 10, 20000m, 1),
            new OrderDetail(4, 2, 4, 8.00m, 2),

            // Order 3 details
            new OrderDetail(5, 3, 9, 32.00m, 2),
        };
    }

    public override OrderState[] GetOrderStateData()
    {
        return new[]
        {
            new OrderState(1, "New Order"),
            new OrderState(2, "Cancelled by user"),
            new OrderState(3, "Cancelled by administrator"),
            new OrderState(4, "Confirmed"),
            new OrderState(5, "Moved to delivery company"),
            new OrderState(6, "In delivery"),
            new OrderState(7, "Delivered to client"),
            new OrderState(8, "Delivery confirmed by client"),
        };
    }

    public override Product[] GetProductData()
    {
        return new[]
        {
            new Product(1, 1, 1, "Sweet red apples", 10.11m),
            new Product(2, 2, 1, "Ripe bananas", 5.05m),
            new Product(3, 3, 1, "Juicy oranges", 15.00m),
            new Product(4, 4, 1, "Still water 1L", 8.00m),
            new Product(5, 5, 1, "Orange juice 1L", 20.00m),
            new Product(6, 7, 2, "Big carrots 1kg", 12.23m),
            new Product(7, 8, 2, "Potatoes 1kg", 10.02m),
            new Product(8, 9, 2, "Atlantic cod 1kg", 32.00m),
            new Product(9, 10, 4, "Fresh milk 1L", 18.50m),
            new Product(10, 11, 3, "Smartphone X", 20000m),
            new Product(11, 12, 3, "Laptop Pro 15\"", 40000m),
        };
    }

    public override ProductTitle[] GetProductTitleData()
    {
        return new[]
        {
            new ProductTitle(1, "Red Apple", 1),         // fruits
            new ProductTitle(2, "Banana", 1),
            new ProductTitle(3, "Orange", 1),
            new ProductTitle(4, "Water", 2),            // water
            new ProductTitle(5, "Juice", 13),           // Juice category
            new ProductTitle(6, "Beer", 14),            // alcohol drinks
            new ProductTitle(7, "Carrot", 3),           // vegetables
            new ProductTitle(8, "Potato", 3),
            new ProductTitle(9, "Cod", 4),              // seafood
            new ProductTitle(10, "Milk", 7),            // milk food
            new ProductTitle(11, "Smartphone X", 8),    // smartphones
            new ProductTitle(12, "Laptop Pro", 9),      // laptop
        };
    }

    public override User[] GetUserData()
    {
        return new[]
        {
            new User(1, "System", "Administrator", "admin", "admin", 1),
            new User(2, "John", "Doe", "john", "1234", 2),
            new User(3, "Jane", "Smith", "jane", "1234", 2),
        };
    }

    public override UserRole[] GetUserRoleData()
    {
        return new[]
        {
            new UserRole(1, "Admin"),
            new UserRole(2, "Registered"),
            new UserRole(3, "Guest"),
        };
    }
}
