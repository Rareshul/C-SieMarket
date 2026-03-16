using ConsoleApp1.servicer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.domain;
namespace ConsoleApp1.main
{
    public class ui
    {
        static void AddClient(Service service)
        {
            Console.WriteLine("Id is: ");
            string id = Console.ReadLine();

            Console.WriteLine("Name is: ");
            string name = Console.ReadLine();

            try
            {
                int id_int = int.Parse(id);
                service.Create_Client(id_int, name);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        static void AddItem(Service service)
        {
            Console.WriteLine("Id is: ");
            string id = Console.ReadLine();

            Console.WriteLine("Name is: ");
            string name = Console.ReadLine();

            Console.WriteLine("Price is: ");
            string price = Console.ReadLine();

            try
            {
                int id_int = int.Parse(id);
                int int_price = int.Parse(price);
                service.Create_Item(id_int, name, int_price);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        static void AddOrder(Service service)
        {
            Console.WriteLine("Id order is: ");
            string id_order = Console.ReadLine();
            Console.WriteLine("Id client that placed the order is: ");
            string id_client = Console.ReadLine();
            Console.WriteLine("How many items client wants to purchase: ");
            string count = Console.ReadLine();

            try
            {
                int int_id_order = int.Parse(id_order);
                int int_id_client = int.Parse(id_client);
                int int_count = int.Parse(count);
                Dictionary<int, int> items = new Dictionary<int, int>();

                for (int i = 0; i < int_count; i++)
                {
                    Console.WriteLine("Id item is: ");
                    string id_item = Console.ReadLine();
                    Console.WriteLine("The quantity is: ");
                    string quantity = Console.ReadLine();

                    int int_id_item = int.Parse(id_item);
                    int int_quantity = int.Parse(quantity);

                    items.Add(int_id_item, int_quantity);
                    
                }

                service.Create_Order(int_id_order, int_id_client, items);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);

            }
        }

        static void ListClients(Service service)
        {
            List<Client> clients = new List<Client>();

            clients = service.Print_List_Clients();

            foreach(Client client in clients)
            {
                Console.WriteLine("Id:" + client.getId() + " " + "Name:" + client.getName());
            }
        }

        static void ListItems(Service service)
        {
            List<Item> items = new List<Item>();

            items = service.Print_List_Items();

            foreach (Item item in items)
            {
                Console.WriteLine("Id:" + item.getId() + " " + "Name:" + item.getName() + " " + item.getPrice());
            }
        }

        static void ListOrders(Service service)
        {
            List<Order_item_view> order_items = new List<Order_item_view>();
            order_items = service.Print_list_Orders();
            foreach (var item in order_items)
            {
                Console.WriteLine("Id order:" + item.get_IdOrder() + " " + "Id client:" + item.get_IdClient() + " " + "Products:");
                foreach(var product in item.get_ListItems())
                {
                    Item item_data = service.Get_Item_Byid(product.get_IdItem());
                    Console.WriteLine("\t>" + "Item id:" + product.get_IdItem() + " " + "Item quantity:" + product.get_Quantity() + " " + "Item price:" + item_data.getPrice() + " " + "Item name:" + item_data.getName());
                  
                }
            }

        }
        static void PrintOrderDetails(Service service, int id_order)
        {
            List<Order_item_view> order_items = new List<Order_item_view>();
            order_items = service.Print_list_Orders();
            foreach (var item in order_items)
            {
                if (item.get_IdOrder() == id_order)
                {
                    Console.WriteLine("Id order:" + item.get_IdOrder() + " " + "Id client:" + item.get_IdClient() + " " + "Products:");
                    foreach (var product in item.get_ListItems())
                    {
                        Item item_data = service.Get_Item_Byid(product.get_IdItem());
                        Console.WriteLine("\t>" + "Item id:" + product.get_IdItem() + " " + "Item quantity:" + product.get_Quantity() + " " + "Item price:" + item_data.getPrice() + " " + "Item name:" + item_data.getName());

                    }
                }
            }
        }

        static void ComputeOrder(Service service)
        {
            Console.WriteLine("The id of the order: ");
            string id = Console.ReadLine();
            int int_id = int.Parse(id);

            double sum = 0;

            sum = service.Compute_Order_Price(int_id);
            List<Order_item> items = new List<Order_item>();
            PrintOrderDetails(service, int_id);
            Console.WriteLine("The total price of the order is: " + sum);

        }

        static void BestCustomers(Service service)
        {
            Dictionary<int, (string, double)> best_clients = service.Find_Best_Customer();

            foreach(var client in best_clients)
            {
                int id = client.Key;
                string name = client.Value.Item1;
                double amount_spent = client.Value.Item2;

                Console.WriteLine("The most valuable customers are: " + "\n" + "Id:" + id + " " + "name:" + name + " " + "Amount spent:"  + amount_spent);
            }
        }

        static void PopularProducts(Service service)
        {
            Dictionary<int, (string, double)> popular_products = service.Find_Popular_Product();

            foreach (var client in popular_products)
            {
                int id = client.Key;
                string name = client.Value.Item1;
                double quantity = client.Value.Item2;

                Console.WriteLine("The most popular products are: " + "\n" + "Id:" + id + " " + "name:" + name + " " + "Quantity:" + quantity);
            }
        }

        static void Main()
        {
            string data_base_path = AppDomain.CurrentDomain.BaseDirectory + "app.db";
            Service service = new Service(data_base_path);
            while (true)
            {
                Console.WriteLine("0. Exit");
                Console.WriteLine("1. Add new client");
                Console.WriteLine("2. Add new item");
                Console.WriteLine("3. Add new order");
                Console.WriteLine("4. Print clients");
                Console.WriteLine("5. Print items");
                Console.WriteLine("6. Print orders");
                Console.WriteLine("7. Compute order price");
                Console.WriteLine("8. Find most valuable customer");
                Console.WriteLine("9. Find most popular product");
                string option = Console.ReadLine();

                if (option == "0")
                {
                    Console.WriteLine("Bye bye!");
                    break;
                }
                else if (option == "1")
                {
                    AddClient(service);
                }
                else if (option == "2")
                {
                    AddItem(service);
                }
                else if (option == "3")
                {
                    AddOrder(service);
                }
                else if (option == "4")
                {
                    ListClients(service);
                }
                else if (option == "5")
                {
                    ListItems(service);
                }
                else if (option == "6")
                {
                    ListOrders(service);
                }
                else if (option == "7")
                {
                    ComputeOrder(service);
                }
                else if(option == "8")
                {
                    BestCustomers(service);
                }
                else if (option == "9")
                {
                    PopularProducts(service);
                }
                else
                {
                    Console.WriteLine("Option does not exists");
                }
                
            }
        }
    }
}
