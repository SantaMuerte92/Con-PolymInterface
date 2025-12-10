using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Con_PolymInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<IMoveable> moveables = new List<IMoveable>()
            {
                new Mensch(),
                new PKW(),
                new Zug()
            };
            foreach (var moveable in moveables)
            {
                Console.WriteLine(moveable.ToString());
                Console.WriteLine(moveable.move());
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}
