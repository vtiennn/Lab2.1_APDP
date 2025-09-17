using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab2._1_APDP
{
    public class LibraryCatalog
    {
        private List<LibraryItem> items = new List<LibraryItem>();

        public void AddItem(LibraryItem item)
        {
            items.Add(item);
        }

        public List<LibraryItem> FindItem(string query)
        {
            return items.Where(item => item.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                                    || item.Author.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void DisplayItems()
        {
            foreach (var item in items)
            {
                string type = item is Book ? "Book" : item is DVD ? "DVD" : "Item";
                Console.WriteLine($"{type}: {item.Title}, Author: {item.Author}, Available: {item.Available}");
            }
        }
    }
}