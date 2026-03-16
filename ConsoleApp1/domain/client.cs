using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.domain
{
    public class Client
    {
        private int _id;
        private string _name;
        public Client(int id, string name)
        {
            _id = id;
            _name = name;
        }

        public int getId()
        {
            return _id;
        }

        public string getName()
        {
            return _name;
        }

    }
}   
