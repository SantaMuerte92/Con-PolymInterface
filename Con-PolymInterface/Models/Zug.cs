using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Con_PolymInterface
{
    internal class Zug : IMoveable
    {

        public string move()
        {
            return "Der Zug fährt auf den Schienen.";
        }

        public override string ToString()
        {
            return "Ich bin ein Zug.";
        }
    }
}
