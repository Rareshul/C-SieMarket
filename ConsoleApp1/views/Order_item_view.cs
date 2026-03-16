using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.domain
{
    public class Order_item_view
    {
        private int _id_order;
        private int _id_client;
        private List<Order_item> _items;
        public Order_item_view(int id_order, int id_client, List<Order_item> items)
        {
            _id_order = id_order;
            _id_client = id_client;
            _items = items;
        }

        public int get_IdOrder()
        {
            return _id_order;
        }

        public int get_IdClient()
        {
            return _id_client;
        }

        public List<Order_item> get_ListItems()
        {
            return _items;
        }
    }
}
