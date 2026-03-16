using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.domain
{
    public class Item
    {
        private int _id;
        private string _name;
        private int _price;
        public Item(int id, string name, int price)
        {
            _id = id;
            _name = name;
            _price = price;
        }

        public int getId()
        {
            return _id;
        }

        public string getName()
        {
            return _name;
        }

        public int getPrice()
        {
            return _price;
        }


    }
}
