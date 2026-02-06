using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enum_SwitchExp
{
 
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the state name");
            string input = Console.ReadLine();
            State state = State.Andhrapradesh;
            State state1 = State.Goa;
            if (input == "Goa")
            {
                state=State.Goa;
            }
            else if (input == "Kerala")
            {
                state1 = State.Kerala;
            }
            else if (input == "Maharashtra")
            {
                state = State.Maharashtra;
            }
            else if (input == "Andhrapradesh")
            {
                state1 = State.Andhrapradesh;
            }
            else if (input == "Bihar")
            {
                state = State.Bihar;
            }
            var data = States.Selectstate(state);
            Console.WriteLine(data);    
            Console.ReadLine();

        }
    }
}
