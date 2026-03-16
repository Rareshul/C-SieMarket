using ConsoleApp1.domain;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleApp1.repo
{
    public class Repo
    {
        private string connectionString;
        public Repo(string data_base_path)
        {

            connectionString = "Data source=" + data_base_path;
            var connection = new SqliteConnection(connectionString);
            connection.Open();
            var create_table_clients_sql = "CREATE TABLE IF NOT EXISTS Clients(id INTEGER PRIMARY KEY, name TEXT)";
            var create_table_items_sql = "CREATE TABLE IF NOT EXISTS Items(id INTEGER PRIMARY KEY, name TEXT, price INTEGER)";
            var create_table_orders_sql = "CREATE TABLE IF NOT EXISTS Orders(id INTEGER PRIMARY KEY, id_client INTEGER, FOREIGN KEY (id_client) REFERENCES Clients(id))";
            var create_table_orders_items_sql = "CREATE TABLE IF NOT EXISTS OrdersItems(id_order INTEGER, id_item INTEGER, quantity INTEGER, FOREIGN KEY (id_order) REFERENCES Orders(id), FOREIGN KEY (id_item) REFERENCES Items(id))";

            var command_Create_table_clients = new SqliteCommand(create_table_clients_sql, connection);
            var command_Create_table_items = new SqliteCommand(create_table_items_sql, connection);
            var command_Create_table_orders = new SqliteCommand(create_table_orders_sql, connection);
            var command_Create_table_orders_items = new SqliteCommand(create_table_orders_items_sql, connection);

            command_Create_table_clients.ExecuteNonQuery();
            command_Create_table_items.ExecuteNonQuery();
            command_Create_table_orders.ExecuteNonQuery();
            command_Create_table_orders_items.ExecuteNonQuery();

            connection.Close();

        }

        public void Store_Client(Client client)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO Clients (id,name) VALUES (@id,@name)";
            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", client.getId());
            command.Parameters.AddWithValue("@name", client.getName());

            command.ExecuteNonQuery();

            connection.Close();
        }

        public void Store_Item(Item item)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO Items(id,name,price) VALUES (@id,@name,@price)";
            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", item.getId());
            command.Parameters.AddWithValue("@name", item.getName());
            command.Parameters.AddWithValue("@price", item.getPrice());

            command.ExecuteNonQuery();

            connection.Close();
        }

        public void Store_Order(Order order)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO Orders(id,id_client) VALUES (@id,@id_client)";
            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", order.getId());
            command.Parameters.AddWithValue("@id_client", order.getId_client());

            command.ExecuteNonQuery();

            connection.Close();
        }

        public void Store_Order_Item(Order_item order_item)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO OrdersItems(id_order,id_item,quantity) VALUES (@id_order,@id_item,@quantity)";
            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id_order", order_item.get_IdOrder());
            command.Parameters.AddWithValue("@id_item", order_item.get_IdItem());
            command.Parameters.AddWithValue("@quantity", order_item.get_Quantity());

            command.ExecuteNonQuery();

            connection.Close();
        }

        public List<Client> List_Clients()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Clients";
            var command = new SqliteCommand(sql, connection);
            var reader = command.ExecuteReader();
            List<Client> clients = new List<Client>();
           
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var id = reader.GetInt32(0);
                    var name = reader.GetString(1);

                    Client client = new Client(id, name);
                    clients.Add(client);
                }
            }
           
            connection.Close();
            return clients;

        }

        public List<Item> List_Items()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Items";
            var command = new SqliteCommand(sql, connection);
            var reader = command.ExecuteReader();
            List<Item> items = new List<Item>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var id = reader.GetInt32(0);
                    var name = reader.GetString(1);
                    var price = reader.GetInt32(2);

                    Item item = new Item(id, name, price);
                    items.Add(item);
                }
            }
            connection.Close();
            return items;

        }

        public List<Order_item> Get_Order_Items(int id_order)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM OrdersItems where id_order = @id_order";
            var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id_order", id_order);
            var reader = command.ExecuteReader();
            List<Order_item> order_items = new List<Order_item>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var id_item = reader.GetInt32(1);
                    var quantity = reader.GetInt32(2);
                    Order_item order_item = new Order_item(id_order, id_item, quantity);

                    order_items.Add(order_item);
                }
            }
            connection.Close();
            return order_items;
        }

        public List<Order_item_view> List_Orders()
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Orders";
            var command = new SqliteCommand(sql, connection);
            var reader = command.ExecuteReader();

            List<Order> orders = new List<Order>();
            List<Order_item> items = new List<Order_item>();
            List<Order_item_view> items_view = new List<Order_item_view>();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var id_order = reader.GetInt32(0);
                    var id_client = reader.GetInt32(1);
                    items = Get_Order_Items(id_order);
                    Order_item_view new_order = new Order_item_view(id_order, id_client, items);
                    items_view.Add(new_order);    
                }
            }
            connection.Close();
            return items_view;

        }

        public Item Get_Item_Byid(int id_item)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Items where id = @id";
            var command = new SqliteCommand(sql, connection);
            
            command.Parameters.AddWithValue("@id", id_item);
            var reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var id = reader.GetInt32(0);
                    var name = reader.GetString(1);
                    var price = reader.GetInt32(2);
                    Item item = new Item(id, name, price);
                    connection.Close();
                    return item;

                }
            }
            connection.Close();
            throw new Exception("Item was not found");
        }

        public Client Get_Client_Byid(int id_client)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Clients where id = @id";
            var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id_client);
            var reader = command.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    var id = reader.GetInt32(0);
                    var name = reader.GetString(1);
                    Client client = new Client(id, name);
                    connection.Close();
                    return client;

                }
            }
            connection.Close();
            throw new Exception("Item was not found");
        }


    }



}
