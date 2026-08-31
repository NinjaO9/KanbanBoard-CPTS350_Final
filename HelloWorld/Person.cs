using System;
using System.Runtime.ExceptionServices;

namespace ConsoleApplication1
{
    public class Person
    {
        public Person(string first, string last)
        {
            firstname = first;
            lastname = last;
        }
        public string Name
        {
            get => firstname + ' ' + lastname;
            private set { ; }
        }

        private string firstname;
        private string lastname;
    }
}