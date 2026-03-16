using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.domain;
using ConsoleApp1.repo;

namespace ConsoleApp1.servicer
{
    public class Service
    {
        private readonly Repo _repo;

        public Service(string data_base_path)
        {
             _repo = new Repo(data_base_path);
        }

        public void Create_Client(int id, string nume)
        {
            Client client = new Client(id, nume);
            _repo.Store_Client(client);
        }

        public void Create_Item(int id, string nume, int price)
        {
            Item item = new Item(id, nume, price);
            _repo.Store_Item(item);
        }

        public void Create_Order(int id_order, int id_client, Dictionary<int,int> items)
        {
            Order order = new Order(id_order, id_client);
            _repo.Store_Order(order);

            foreach(var item in items)
            {
                var _id_item = item.Key; 
                var _quantity = item.Value;

                Order_item order_item = new Order_item(id_order, _id_item, _quantity);
                _repo.Store_Order_Item(order_item);
            }
        }
        public List<Client> Print_List_Clients()
        {
            List<Client> clients = new List<Client>();
            clients = _repo.List_Clients();

            return clients;
        }

        public List<Item> Print_List_Items()
        {
            List<Item> items = new List<Item>();
            items = _repo.List_Items();

            return items;
        }

        public List<Order_item_view> Print_list_Orders()
        {
            List<Order_item_view> order_items = new List<Order_item_view>();

            order_items = _repo.List_Orders();

            return order_items;
        }

        public Item Get_Item_Byid(int id_item)
        {
            Item item = _repo.Get_Item_Byid(id_item);

            return item;
        }

        public double Compute_Order_Price(int id_order)
        {
            List<Order_item> items = new List<Order_item>();

            items = _repo.Get_Order_Items(id_order);

            double sum = 0;

            foreach(var item in items)
            {
                Item item_data = _repo.Get_Item_Byid(item.get_IdItem());
                var quantity = item.get_Quantity();
                sum = sum + item_data.getPrice() * quantity;
            }

            if (sum > 500)
            {
                sum = 0.9 * sum;
            }

            return sum;
        }

        public Dictionary<int, (string,double)> Find_Best_Customer()
        {
            List<Order_item_view> orders = new List<Order_item_view>();
            Dictionary<int, (string, double)> best_customers = new Dictionary<int, (string, double)>();
            Dictionary<int, (string, double)> best_customers2 = new Dictionary<int, (string, double)>();
            Dictionary<int, double> sums = new Dictionary<int, double>();

            orders = _repo.List_Orders();

            foreach(var order in orders)
            {
                if (sums.Keys.Contains(order.get_IdClient()))
                {
                    sums[order.get_IdClient()] += Compute_Order_Price(order.get_IdOrder());
                }
                else
                {
                    sums[order.get_IdClient()] = Compute_Order_Price(order.get_IdOrder());
                }
            }

            foreach (var customer in sums)
            {
                int id = customer.Key;
                double amount_spent = customer.Value;
                Client client = _repo.Get_Client_Byid(id);

                string name = client.getName();

                best_customers.Add(id, (name, amount_spent));

            }

            double max = 0;

            foreach(var customer in best_customers)
            {
                int id = customer.Key;
                string name = customer.Value.Item1;
                double amount_spent = customer.Value.Item2;

                if (amount_spent == max)
                {
                    best_customers2.Add(id, (name,amount_spent));
                }
                else if (amount_spent > max)
                {
                    best_customers2.Clear();
                    best_customers2.Add(id, (name, amount_spent));
                    max = amount_spent;
                }
            }

            return best_customers2;
        }

        public Dictionary<int, (string, double)> Find_Popular_Product()
        {
            List<Order_item_view> orders = new List<Order_item_view>();
            Dictionary<int, (string, double)> popular_products  = new Dictionary<int, (string, double)>();
            Dictionary<int, (string, double)> popular_products2  = new Dictionary<int, (string, double)>();
            Dictionary<int, double> quantities = new Dictionary<int, double>();

            orders = _repo.List_Orders();

            foreach (var order in orders)
            {
                foreach (var item in order.get_ListItems())
                {
                    if (quantities.Keys.Contains(item.get_IdItem()))
                    {
                        quantities[item.get_IdItem()] += item.get_Quantity();
                    }
                    else
                    {
                        quantities[item.get_IdItem()] = item.get_Quantity();
                    }
                }
            }

            foreach(var item in quantities)
            {
                int id = item.Key;
                double quantity = item.Value;
                Item item_data = _repo.Get_Item_Byid(id);
                string name = item_data.getName();

                popular_products.Add(id, (name, quantity));
            }

            double max = 0;

            foreach (var item in popular_products)
            {
                int id = item.Key;
                string name = item.Value.Item1;
                double quantity = item.Value.Item2;

                if (quantity == max)
                {
                    popular_products2.Add(id, (name, quantity));
                }
                else if (quantity > max)
                {
                    popular_products2.Clear();
                    popular_products2.Add(id, (name, quantity));
                    max = quantity;
                }
            }

            return popular_products2;
        }
    }
}
