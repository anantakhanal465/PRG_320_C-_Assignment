using System;
using Week3Library.CustomException;
using Week3Library.Interface;
using Week3Library.Utilities;

namespace Week3Library.Model
{
    // Book item derived from LibraryItemBase
    public class Book : LibraryItemBase
    {
        // Author name
        private string _author = string.Empty;

        // Author property with validation
        public string Author
        {
            get => _author;
            set => _author = ValidateAuthor(value);
        }

        // Constructor with author
        public Book(string title, string publisher, int publicationYear, string author)
            : base(title, publisher, publicationYear)
        {
            Author = author;
        }

        // Validate author name
        private string ValidateAuthor(string value)
        {
            value = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidItemDataException("Author cannot be null or empty.");
            }
            if (value.Length < 5)
            {
                throw new InvalidItemDataException("Author must be at least 5 characters long.");
            }
            if (!char.IsUpper(value[0]))
            {
                value = char.ToUpper(value[0]) + value[1..];
            }
            return value;
        }

        // Show book details
        public override void DisplayInfo()
        {
            Helper.TypeWrite($"[Book] Title: {Title}, Author: {Author}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
