using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Con_PolymInterface
{
    internal class PKW : IMoveable
    {
        public string move()
        {
            return "Der PKW fährt auf der Straße.";
        }

        public override string ToString()
        {
            return "Ich bin ein PKW.";
        }

    }
}
