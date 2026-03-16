using ConsoleApp1.domain;
using ConsoleApp1.servicer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;

namespace SieMarket_UnitTests
{
    [TestClass]
    public class Service_Test
    {

        [TestMethod]
        public void Test_Create_Client()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "Test_Create_Client.db";
            if (File.Exists(data_base_path))
            {
                File.Delete(data_base_path);
            }

            var service = new Service(data_base_path);
            service.Create_Client(1, "Rares");

            List<Client> clients = new List<Client>();

            clients = service.Print_List_Clients();

            Assert.AreEqual(clients[0].getName(), "Rares");
            Assert.AreEqual(clients[0].getId(), 1);

        }

        [TestMethod]
        public void Test_Create_Item()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "Test_Create_Item.db";
            if (File.Exists(data_base_path))
            {
                File.Delete(data_base_path);
            }
            var service = new Service(data_base_path);
            service.Create_Item(1, "CocaCola", 50);

            List<Item> items = new List<Item>();

            items = service.Print_List_Items();

            Assert.AreEqual(items[0].getId(), 1);
            Assert.AreEqual(items[0].getName(), "CocaCola");
            Assert.AreEqual(items[0].getPrice(), 50);
        }

        [TestMethod]
        public void Test_Create_Order()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "Test_Create_Order.db";
            if (File.Exists(data_base_path))
            {
                File.Delete(data_base_path);
            }
            var service = new Service(data_base_path);

            service.Create_Client(1, "Rares"); ;
            service.Create_Item(1, "Cola", 30);
            Dictionary<int, int> items = new Dictionary<int, int>();
            items.Add(1, 30);

            service.Create_Order(1, 1, items);
            List<Order_item_view> order = new List<Order_item_view>();
            order = service.Print_list_Orders();
            Order_item item1 = new Order_item(1, 1, 1);

            Assert.AreEqual(order[0].get_IdClient(), 1);
            Assert.AreEqual(order[0].get_IdOrder(), 1);
        }

        [TestMethod]

        public void Test_Compute_Price()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "Test_Compute.db";
            if (File.Exists(data_base_path))
            {
                File.Delete(data_base_path);
            }
            var service = new Service(data_base_path);
            service.Create_Client(1, "Rares");
            service.Create_Client(2, "Andrei");
            service.Create_Item(1, "Cola", 30);
            service.Create_Item(2, "Fanta", 10);
            Dictionary<int, int> items = new Dictionary<int, int>();
            items.Add(1, 30);
            items.Add(2, 10);

            service.Create_Order(1, 1, items);
            double sum = service.Compute_Order_Price(1);
            Assert.AreEqual(sum, 900);

        }

        [TestMethod]
        public void Test_Best_Customer()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "Test_Best.db";
            if (File.Exists(data_base_path))
            {
                File.Delete(data_base_path);
            }
            var service = new Service(data_base_path);
            service.Create_Client(1, "Rares");
            service.Create_Client(2, "Andrei");
            service.Create_Item(1, "Cola", 30);
            service.Create_Item(2, "Fanta", 10);
            Dictionary<int, int> items = new Dictionary<int, int>();
            items.Add(1, 30);
            items.Add(2, 10);

            Dictionary<int, int> items2 = new Dictionary<int, int>();
            items2.Add(1, 10);
            items2.Add(2, 5);

            service.Create_Order(1, 1, items);
            service.Create_Order(2, 2, items2);

            Dictionary<int, (string, double)> best_customers = service.Find_Best_Customer();
            Assert.AreEqual(best_customers[1].Item1, "Rares");
            Assert.AreEqual(best_customers[1].Item2, 900);
            Assert.AreEqual(best_customers.Count, 1);
        }

        [TestMethod]
        public void Test_Best_Product()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "Test_Best_Product.db";
            if (File.Exists(data_base_path))
            {
                File.Delete(data_base_path);
            }

            var service = new Service(data_base_path);
            service.Create_Client(1, "Rares");
            service.Create_Client(2, "Andrei");
            service.Create_Item(1, "Cola", 30);
            service.Create_Item(2, "Fanta", 10);
            Dictionary<int, int> items = new Dictionary<int, int>();
            items.Add(1, 30);
            items.Add(2, 10);

            Dictionary<int, int> items2 = new Dictionary<int, int>();
            items2.Add(1, 10);
            items2.Add(2, 5);

            service.Create_Order(1, 1, items);
            service.Create_Order(2, 2, items2);

            Dictionary<int, (string, double)> best_product = service.Find_Popular_Product();
            Assert.AreEqual(best_product[1].Item1, "Cola");
            Assert.AreEqual(best_product[1].Item2, 40);
            Assert.AreEqual(best_product.Count, 1);

        }
    }
}
