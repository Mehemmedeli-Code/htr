using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    internal class Student
    {

        public string Name;
        public string Surname;

        private int _age;
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value > 0)
                {
                    _age = value;
                }
                else
                {
                    return;
                }

            }
        }









        public Student(string name, string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;


        }





        public void PrintInfo()
        {
            Console.WriteLine($"Name is {Name}, Surname is {Surname}, Age is {Age}");
        }

        public bool IsValidName(string name)
        {
            if (name.Length < 3)
            {
                return false;
            }
            //s1
            for (int i = 0; i < name.Length; i++)
            {
                if (!char.IsLetter(name[i]))
                {
                    return false;
                }

            }

            return true;
        }

        public void CapitalizeName(string name)
        {

            name.Trim();

            for (int i = 0; i < name.Length; i++)
            {
                name[i].ToString().ToUpper();
                name.Trim(name[i]);

            }
        }



    }

}
