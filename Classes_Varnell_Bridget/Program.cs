using System;

namespace Classes_Varnell_Bridget
{
    class Program
    {
        static void Main(string[] args)
        {
            //Create a new Greetings object
            Greetings greetings = new Greetings();
            //Call the Welcome method from the Greetings class
            greetings.Welcome();
            //Ask user for their name
            Console.WriteLine("What is your name traveler?");
            string userName = Console.ReadLine();

            //Call the Hello method and pass in a name
            greetings.Hello("Lorraine");
        }
    }
}