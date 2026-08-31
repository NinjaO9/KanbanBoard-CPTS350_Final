using System;
using System.Runtime.ExceptionServices;

namespace ConsoleApplication1
{
    public class Person
    {
        private string _firstname;
        private string _lastname;
        
        public Person(string first = "", string last = "")
        {
            _firstname = first;
            _lastname = last;
        }
        
        public string Name => _firstname + ' ' + _lastname;
        
        public void setFirst(string name) => _firstname = name;
        public void setLast(string name) => _lastname = name;

        public void setName(string name = "")
        {
            string[] names = name.Split(' ');
            _firstname = names[0];
            if (names.Length > 1) _lastname = names[1];
        }
    }
}