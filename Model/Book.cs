// Book.cs - Represents a book item in the library system
// File: Model/Book.cs
// Represents a Book, which is a type of Item
// Adds Author property with validation and overrides DisplayInfo

using System;
using Week3AppLibrary.CustomException;

namespace Week3AppLibrary.Model
{
    public class Book : Item
    {
        // ---------- Constructors ----------
        public Book() : base() { }

        public Book(string title, string publisher, int publicationYear)
            : base(title, publisher, publicationYear)
        {
        }

        // ---------- Display Info ----------
        public override void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
