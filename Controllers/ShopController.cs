using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp.Controllers;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleApp1;
using ConsoleMenu;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Data;

namespace ConsoleApp.Services
{
    public static class ShopController
    {
        private static StoreDbContext context = UserMenuController.Context;

        public static void AddOrder()
        {
            throw new NotImplementedException();
        }

        public static void UpdateOrder()
        {
            throw new NotImplementedException();
        }

        public static void DeleteOrder()
        {
            throw new NotImplementedException();
        }

        public static void ShowOrder()
        {
            throw new NotImplementedException();
        }

        public static void ShowAllOrders()
        {
            var orderService = new CustomerOrderService(context);
            var stateService = new OrderStateService(context);
            IEnumerable<CustomerOrderModel> orders;
            if (UserMenuController.IsAdmin())
            {
                orders = orderService.GetAll().Cast<CustomerOrderModel>();
            }
            else
            {
                var userId = UserMenuController.GetCurrentUserId();
                orders = orderService.GetByUserId(userId);
            }

            foreach (var order in orders)
            {
                var stateModel = (OrderStateModel)stateService.GetById(order.OrderStateId);
                var stateName = stateModel != null ? stateModel.StateName : string.Empty;
                Console.WriteLine($"{order.Id}: {order.OperationTime} - {stateName}");
            }
        }

        public static void AddOrderDetails()
        {
            throw new NotImplementedException();
        }

        public static void UpdateOrderDetails()
        {
            throw new NotImplementedException();
        }

        public static void DeleteOrderDetails()
        {
            throw new NotImplementedException();
        }

        public static void ShowAllOrderDetails()
        {
            throw new NotImplementedException();
        }

        public static void ProcessOrder()
        {
            throw new NotImplementedException();
        }

        public static void CancelOrder()
        {
            Console.WriteLine("Input order id to cancel");
            var text = Console.ReadLine();
            if (!int.TryParse(text, out var orderId))
            {
                return;
            }

            var orderService = new CustomerOrderService(context);
            if (UserMenuController.IsAdmin())
            {
                orderService.CancelByAdmin(orderId);
            }
            else
            {
                orderService.CancelByUser(orderId);
            }
        }

        public static void ConfirmOrderDelivery()
        {
            Console.WriteLine("Input order id to confirm delivery");
            var text = Console.ReadLine();
            if (!int.TryParse(text, out var orderId))
            {
                return;
            }

            var orderService = new CustomerOrderService(context);
            orderService.ConfirmDelivery(orderId);
        }

        public static void ChangeOrderStatus()
        {
            if (!UserMenuController.IsAdmin())
            {
                return;
            }

            Console.WriteLine("Input order id");
            var orderText = Console.ReadLine();
            if (!int.TryParse(orderText, out var orderId))
            {
                return;
            }

            var stateService = new OrderStateService(context);
            var states = stateService.GetAll().Cast<OrderStateModel>();
            Console.WriteLine("Available statuses:");
            foreach (var state in states)
            {
                Console.WriteLine(state.ToString());
            }

            Console.WriteLine("Input new status id");
            var statusText = Console.ReadLine();
            if (!int.TryParse(statusText, out var statusId))
            {
                return;
            }

            var orderService = new CustomerOrderService(context);
            orderService.ChangeStatus(orderId, statusId);
        }

        public static void ShowAllOrderStates()
        {
            var service = new OrderStateService(context);
            var menu = new ContextMenu(new AdminContextMenuHandler(service, InputHelper.ReadOrderStateModel), service.GetAll);
            menu.Run();
        }
    }
}
