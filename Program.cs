using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_copyconstructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            employee emp1 = new employee();
            employee emp2 = new employee(emp1);
            emp1.displayempinfo();
            emp2.displayempinfo();
            Console.ReadLine();
        }
    }
}
