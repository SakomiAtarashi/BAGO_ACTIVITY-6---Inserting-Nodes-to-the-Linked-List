using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAGO_ACTIVITY_6___Inserting_Nodes_to_the_Linked_List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize LinkedList
            LinkedList<string> friends = new LinkedList<string>();

            int numberOfFriends;

            // Input validation using while loop
            while (true)
            {
                Console.Clear();
                Console.WriteLine("How many friends do you have? (1 to 5)");

                if (int.TryParse(Console.ReadLine(), out numberOfFriends) &&
                    numberOfFriends >= 1 && numberOfFriends <= 5)
                {
                    break; // valid input, exit loop
                }

                Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                Console.ReadKey();
            }

            // User input
            Console.WriteLine("\nEnter the names of your friends:\n");

            for (int i = 1; i <= numberOfFriends; i++)
            {
                Console.Write("Friend #" + i + ": ");
                string friendName = Console.ReadLine();
                friends.AddLast(friendName);
            }

            // Sort friends alphabetically
            var sortedFriends = friends.OrderBy(name => name).ToList();

            Console.Clear();
            Console.WriteLine("Your Friend Names (Sorted):\n");

            // Display sorted names
            foreach (string name in sortedFriends)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("NULL");
            Console.ReadKey();
        }
    }
}
