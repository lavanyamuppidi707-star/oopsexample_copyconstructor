using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_copyconstructor
{
    internal class employee
    {
        int eno;
        string ename;
        int esal;
        public employee()
        {
            Console.WriteLine("enter emp no:");
            eno = int.Parse(Console.ReadLine());
            Console.WriteLine("enter emp no:");
            ename = Console.ReadLine();
            Console.WriteLine("enter salary:");
            esal = int.Parse(Console.ReadLine());
        }
        public employee(employee obj)
        {
            eno = obj.eno;
            ename = obj.ename;
            esal = obj.esal;
        }

           public void displayempinfo()
          {
            Console.WriteLine("emp no is:" + eno);
            Console.WriteLine("emp name is:" + ename);
            Console.WriteLine("salry is:" + esal);
          } 
    } 
 
    class program
    {
    }
}
