using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using backend.models;
using Microsoft.AspNetCore.Mvc;

namespace backend.services
{
    public class OrderService
    {
        private readonly List<Order> _orders = new List<Order>();

        public IEnumerable<Order> GetAll()
        {
            return _orders;
        }

        public Order? CreateOrder(Order order)
        {
            //Validations 

            if (string.IsNullOrWhiteSpace(order.client))
            {
                return null;
            }
            if (order.total < 0)
            {
                return null;
            }
            

            _orders.Add(order); //Adding an Order to the Orders List(_orders)
            return order;
        }
        public Order? EditOrder(Guid id, OrderRequest order)
        {
            //Validations 

            if (string.IsNullOrWhiteSpace(order.client))
            {
                return null;
            }
            if (order.total < 0)
            { 
                return null;
            }


            Order? existingOrder = _orders.FirstOrDefault(_order => _order.ID == id);
            if (existingOrder == null)
            {
                return null;
            }
            existingOrder.client = order.client;
            existingOrder.total = order.total;

            return existingOrder;
        }

        public bool DeleteOrder(Guid id)
        {
            int objectIndex = _orders.FindIndex(order => order.ID == id);
            Console.WriteLine(id);
            Console.WriteLine(objectIndex);
            if (objectIndex < 0) return false;
            _orders.RemoveAt(objectIndex);
            return true;
        }

        public Order? FindOrder(Guid id)
        {
            Order? order = _orders.FirstOrDefault(order => order.ID == id);
            if (order == null)
            {
                return null;
            }
            return order;
        }
    }
}