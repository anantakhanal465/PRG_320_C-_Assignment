using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Week3Library.CustomException;
using Week3Library.Interface;
using Week3Library.Model;

namespace Week3Library.Service
{
    // Service class for library operations
    public class LibraryService
    {
        // List of library items
        private List<ILibraryItem> _items = new();
        // File name for data storage
        private const string FileName = "libraryFile.json";

        // Constructor loads data
        public LibraryService()
        {
            LoadData();
        }

        // Add item to library
        public void AddItem(ILibraryItem item)
        {
            // Check for duplicates against the in-memory collection (loaded from file)
            if (CheckForDuplicates(item))
            {
                throw new DuplicateItemException("An item with the same Title, Publisher, and Publication Year already exists.");
            }

            _items.Add(item);
            SaveData(); // Save data to file after adding item
        }

        // Display all items
        public void DisplayAllItems()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("No items in the library yet.");
                return;
            }

            Console.WriteLine($"Total items: {_items.Count}");
            int index = 1;
            foreach (var item in _items)
            {
                Console.Write($"{index}. ");
                // Polymorphic call: Each item type displays its own format (Book/Magazine/Newspaper).
                item.DisplayInfo();
                index++;
            }
        }

        // Remove item by title
        public void RemoveItem(string title)
        {
            var item = _items.FirstOrDefault(i =>
                string.Equals(i.Title, title, StringComparison.OrdinalIgnoreCase));

            if (item != null)
            {
                _items.Remove(item);
                SaveData();
                Console.WriteLine($"Item '{title}' removed successfully.");
            }
            else
            {
                Console.WriteLine($"Item '{title}' not found.");
            }
        }

        // Search items by title
        // Search items by title
        public void SearchByTitle(string title)
        {
            var results = _items.Where(i =>
                i.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine($"No items found with title containing '{title}'.");
                return;
            }

            Console.WriteLine($"Found {results.Count} item(s):");
            int index = 1;
            foreach (var item in results)
            {
                Console.Write($"{index}. ");
                item.DisplayInfo();
                index++;
            }
        }

        // Sort items by title
        public void SortByTitle()
        {
            _items = _items.OrderBy(i => i.Title).ToList();
            Console.WriteLine("Items sorted by title.");
        }

        // Sort items by year
        public void SortByYear()
        {
            _items = _items.OrderBy(i => i.PublicationYear).ToList();
            Console.WriteLine("Items sorted by publication year.");
        }

        // Check for duplicate items
        private bool CheckForDuplicates(ILibraryItem newItem)
        {
            foreach (var existingItem in _items)
            {
                if (IsDuplicate(existingItem, newItem))
                {
                    return true;
                }
            }
            return false;
        }

        // Check if two items are duplicates
        private bool IsDuplicate(ILibraryItem existingItem, ILibraryItem newItem)
        {
            // STEP 1: Check if both items are of the same type.
            // Items of different types cannot be duplicates.
            if (!AreItemTypesMatching(existingItem, newItem))
            {
                return false;
            }

            // STEP 2: Check common properties shared by all item types.
            if (!AreSharedPropertiesMatching(existingItem, newItem))
            {
                return false;
            }

            // STEP 3: Check item-specific properties based on type.
            return AreItemSpecificPropertiesMatching(existingItem, newItem);
        }

        // Compare item types
        private bool AreItemTypesMatching(ILibraryItem existingItem, ILibraryItem newItem)
        {
            return existingItem.GetType() == newItem.GetType();
        }

        // Compare shared properties
        private bool AreSharedPropertiesMatching(ILibraryItem existingItem, ILibraryItem newItem)
        {
            bool titleMatches = string.Equals(
                existingItem.Title,
                newItem.Title,
                StringComparison.OrdinalIgnoreCase);

            bool publisherMatches = string.Equals(
                existingItem.Publisher,
                newItem.Publisher,
                StringComparison.OrdinalIgnoreCase);

            bool yearMatches =
                existingItem.PublicationYear == newItem.PublicationYear;

            return titleMatches && publisherMatches && yearMatches;
        }

        // Compare item-specific properties
        private bool AreItemSpecificPropertiesMatching(ILibraryItem existingItem, ILibraryItem newItem)
        {
            return (existingItem, newItem) switch
            {
                // For Books: Compare author (case-insensitive)
                (Book existingBook, Book newBook) =>
                    string.Equals(
                        existingBook.Author,
                        newBook.Author,
                        StringComparison.OrdinalIgnoreCase),

                // For Magazines: Compare issue numbers (exact match)
                (Magazine existingMag, Magazine newMag) =>
                    existingMag.IssueNumber == newMag.IssueNumber,

                // For Newspapers: Compare editors (case-insensitive)
                (Newspaper existingNews, Newspaper newNews) =>
                    string.Equals(
                        existingNews.Editor,
                        newNews.Editor,
                        StringComparison.OrdinalIgnoreCase),

                // Unknown type combination - not a duplicate
                _ => false
            };
        }

        // Save data to file
        private void SaveData()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FileName))
                {
                    foreach (var item in _items)
                    {
                        writer.WriteLine(SerializeItem(item));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving library data: {ex.Message}");
            }
        }

        // Load data from file
        private void LoadData()
        {
            try
            {
                if (File.Exists(FileName))
                {
                    _items.Clear();
                    using (StreamReader reader = new StreamReader(FileName))
                    {
                        string? line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            var item = DeserializeItem(line);
                            if (item != null)
                            {
                                _items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading library data: {ex.Message}");
            }
        }

        // Serialize item to string
        private string SerializeItem(ILibraryItem item)
        {
            return item switch
            {
                Book book => $"BOOK|{book.Title}|{book.Publisher}|{book.PublicationYear}|{book.Author}",
                Magazine mag => $"MAGAZINE|{mag.Title}|{mag.Publisher}|{mag.PublicationYear}|{mag.IssueNumber}",
                Newspaper news => $"NEWSPAPER|{news.Title}|{news.Publisher}|{news.PublicationYear}|{news.Editor}",
                _ => string.Empty
            };
        }

        // Deserialize item from string
        private ILibraryItem? DeserializeItem(string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 5)
                return null;

            try
            {
                return parts[0] switch
                {
                    "BOOK" => new Book(parts[1], parts[2], int.Parse(parts[3]), parts[4]),
                    "MAGAZINE" => new Magazine(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4])),
                    "NEWSPAPER" => new Newspaper(parts[1], parts[2], int.Parse(parts[3]), parts[4]),
                    _ => null
                };
            }
            catch
            {
                return null;
            }
        }
    }
}