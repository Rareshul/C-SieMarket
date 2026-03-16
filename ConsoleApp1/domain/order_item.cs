using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.domain
{
    public class Order_item
    {
        private int _id_item;
        private int _id_order;
        private int _quantity;

        public Order_item(int id_order, int id_item, int quantity)
        {
            _id_order = id_order;
            _id_item = id_item;
            _quantity = quantity;
        }

        public int get_IdOrder()
        {
            return _id_order;
        }
        public int get_IdItem()
        {
            return _id_item;
        }
        public int get_Quantity()
        {
            return _quantity;
        }
            
    }
}
