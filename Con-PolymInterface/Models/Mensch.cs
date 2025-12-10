using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Con_PolymInterface
{
    internal class Mensch : IMoveable
    {
        public string move()
        {
            return "Der Mensch geht zu Fuß.";
        }
        public override string ToString()
        {
            return "Ich bin ein Mensch.";
        }

    }
}
