using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Varnell_Bridget
{
    internal class Greetings
    {
        /// <summary>
        /// Displays a welcome message to the user
        /// </summary>
        public void Welcome()
        {
            Console.WriteLine("Hello Traveler, Welcome!");
        }
        /// <summary>
        /// Displays a personalized greeting to the user
        /// </summary>
        /// <param name="name">The name of the user</param>
        public void Hello(string name)
        {
            Console.WriteLine($"{name}, thank you for joinging us today!");
        }
    }
}
