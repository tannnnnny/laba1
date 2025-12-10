using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1;
using ConsoleApp.Helpers;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Data;

namespace ConsoleApp.Controllers
{
    public static class ProductController
    {
        private static StoreDbContext context = UserMenuController.Context;

        public static void AddProduct()
        {
            throw new NotImplementedException();
        }

        public static void UpdateProduct()
        {
            throw new NotImplementedException();
        }

        public static void DeleteProduct()
        {
            throw new NotImplementedException();
        }

        public static void ShowProduct()
        {
            throw new NotImplementedException();
        }

        public static void ShowAllProducts()
        {
            var service = new ProductService(context);
            var items = service.GetAll().Cast<ProductModel>();
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Id}: {item.Description} - {item.UnitPrice}");
            }
        }

        public static void AddCategory()
        {
            var service = new CategoryService(context);
            var model = InputHelper.ReadCategoryiModel();
            service.Add(model);
        }

        public static void UpdateCategory()
        {
            var service = new CategoryService(context);
            var model = InputHelper.ReadCategoryiModel();
            service.Update(model);
        }

        public static void DeleteCategory()
        {
            Console.WriteLine("Input Category Id");
            var text = Console.ReadLine();
            if (!int.TryParse(text, out var id))
            {
                return;
            }

            var service = new CategoryService(context);
            service.Delete(id);
        }

        public static void ShowAllCategories()
        {
            var service = new CategoryService(context);
            var items = service.GetAll().Cast<CategoryModel>();
            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
        }

        public static void AddProductTitle()
        {
            throw new NotImplementedException();
        }

        public static void UpdateProductTitle()
        {
            throw new NotImplementedException();
        }

        public static void DeleteProductTitle()
        {
            throw new NotImplementedException();
        }

        public static void ShowAllProductTitles()
        {
            var service = new ProductTitleService(context);
            var items = service.GetAll().Cast<ProductTitleModel>();
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Id}: {item.Title} (Category {item.CategoryId})");
            }
        }

        public static void AddManufacturer()
        {
            var service = new ManufacturerService(context);
            var model = InputHelper.ReadManufacturerModel();
            service.Add(model);
        }

        public static void UpdateManufacturer()
        {
            var service = new ManufacturerService(context);
            var model = InputHelper.ReadManufacturerModel();
            service.Update(model);
        }

        public static void DeleteManufacturer()
        {
            Console.WriteLine("Input Manufacturer Id");
            var text = Console.ReadLine();
            if (!int.TryParse(text, out var id))
            {
                return;
            }

            var service = new ManufacturerService(context);
            service.Delete(id);
        }

        public static void ShowAllManufacturers()
        {
            var service = new ManufacturerService(context);
            var items = service.GetAll().Cast<ManufacturerModel>();
            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
}