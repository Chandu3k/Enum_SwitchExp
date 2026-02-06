using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enum_SwitchExp
{
    enum State
    {
        Andhrapradesh,
        Bihar,
        Goa,
        Kerala,
        Maharashtra,
    };
    internal class States
    {
        public static string Selectstate(State st)
        {
            switch (st)
            {
                case State.Goa:
                    return "You have selected Gao";
                case State.Kerala:
                    return "You have selected Kerala";
                case State.Maharashtra:
                    return "You have selected Maharashtra";
                case State.Andhrapradesh:
                    return "You have selected Andhrapradesh";
                case State.Bihar:
                    return "You have selected Biahr";
                default:
                    return "Invalid State";
            }
        }
    }
}
