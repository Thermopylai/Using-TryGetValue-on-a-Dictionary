namespace Using_TryGetValue_on_a_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a dictionary to store names and ages
            Dictionary<string, int> ages = new Dictionary<string, int>() 
            {
               {"John", 25 },
               {"Mary", 30 },
               {"Mike", 35 }
            };

            // Variable to hold the age
            int age;
            Console.WriteLine("Trying to get the age for 'John' from the Dictionary object:");
            // Try to get the age for "John"
            if (ages.TryGetValue("John", out age))
            {
                Console.WriteLine($"John is {age} years old.");
            }
            else
            {
                Console.WriteLine("John is not in the dictionary.");
            }
            Console.WriteLine();
            // Array of names to check
            string[] names = { "John", "Mary", "Mike", "Bob" };
            Console.WriteLine("Trying to get the ages from the Dictionary object for all of the names in an array:");
            // Check each name in the array
            foreach (string name in names) {
                // Try to get the age for the current name  
                if (ages.TryGetValue(name, out age))
                {
                    Console.WriteLine($"{name} is {age} years old.");
                }
                else
                {
                    Console.WriteLine($"{name} is not in the dictionary.");
                }
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
