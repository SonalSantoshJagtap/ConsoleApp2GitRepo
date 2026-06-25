using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppforGitJenkins
{
    internal class Program
    {
        public void Sum()
        {
            int a = 10, b = 30, c;
            c = a + b;
            Console.WriteLine("Sum of a and b is :" + c);
        }

        static void Main(string[] args)
        {
            Program p = new Program();
            p.Sum();
        }
    }
}
