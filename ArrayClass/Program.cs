using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[] { "John"," Jane","Bob", "Alice" };
            // Display the original array
            Console.WriteLine("Original array:");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine("Reverse array:");
            // Reverse the array
            Array.Reverse(names);
            // Display the reversed array
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine("Sort array:");
            // Sort the array
            Array.Sort(names);
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            int index = Array.BinarySearch(names, "Bob");
            if (index >= 0)
            {
                Console.WriteLine("Found 'Bob' at index:"+ names[index]);
            }
            else
            {
                Console.WriteLine("'Bob' not found in the array.");
            }
            //copy the array
            string[] namesCopy = new string[names.Length];
            Array.Copy(names, namesCopy, names.Length);
            Console.WriteLine("Copied array:");
            foreach (string name in namesCopy)
            {
                Console.WriteLine(name);
            }
        }
    }
}
