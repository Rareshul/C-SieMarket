using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.domain
{
    public class Order
    {
        private int _id;
        private int _id_client;
        
        public Order(int id, int id_client)
        {
            _id = id;
            _id_client = id_client;
        }

        public int getId()
        {
            return _id;
        }

        public int getId_client()
        {
            return _id_client;
        }
    }
}
