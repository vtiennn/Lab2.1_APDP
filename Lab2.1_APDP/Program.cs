using System;

namespace Lab2._1_APDP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryCatalog catalog = new LibraryCatalog();

            // Add sample items
            catalog.AddItem(new Book("The Hobbit", "J.R.R. Tolkien", new DateTime(1937, 9, 21), "Fantasy"));
            catalog.AddItem(new Book("1984", "George Orwell", new DateTime(1949, 6, 8), "Dystopian"));
            catalog.AddItem(new DVD("Inception", "Christopher Nolan", new DateTime(2010, 7, 16), 148));
            catalog.AddItem(new DVD("The Matrix", "The Wachowskis", new DateTime(1999, 3, 31), 136));

            while (true)
            {
                Console.WriteLine("\nLibrary Catalog:");
                catalog.DisplayItems();
                Console.WriteLine("\nOptions: 1) Find Item 2) Checkout 3) Return 4) Exit");
                Console.Write("Select option: ");
                string option = Console.ReadLine();

                if (option == "1")
                {
                    Console.Write("Enter title or author to search: ");
                    string query = Console.ReadLine();
                    var found = catalog.FindItem(query);
                    if (found.Count == 0)
                        Console.WriteLine("No items found.");
                    else
                        foreach (var item in found)
                            Console.WriteLine($"Found: {item.Title} by {item.Author} (Available: {item.Available})");
                }
                else if (option == "2")
                {
                    Console.Write("Enter title to checkout: ");
                    string title = Console.ReadLine();
                    var found = catalog.FindItem(title);
                    var item = found.Find(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                    if (item != null)
                        item.Checkout();
                    else
                        Console.WriteLine("Item not found.");
                }
                else if (option == "3")
                {
                    Console.Write("Enter title to return: ");
                    string title = Console.ReadLine();
                    var found = catalog.FindItem(title);
                    var item = found.Find(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                    if (item != null)
                        item.ReturnItem();
                    else
                        Console.WriteLine("Item not found.");
                }
                else if (option == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }
    }
}
 