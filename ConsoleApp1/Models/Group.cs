using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    internal class Group
    {

        private string _name;

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (value.Length > 0)
                {
                    _name = value;
                }
            }
        }



        private int _grouplimit;

        public int GroupLimit
        {
            get
            {
                return _grouplimit;
            }
            set
            {
                if (value < 0)
                {
                    _grouplimit = value;
                }
            }
        }


    }
}
