using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ObjectCounter obj1 = new ObjectCounter();
            ObjectCounter obj2 = new ObjectCounter();
            ObjectCounter obj3 = new ObjectCounter();

            Console.WriteLine($"Current object count: {ObjectCounter.GetObjectCount()}");
        }
    }
}
