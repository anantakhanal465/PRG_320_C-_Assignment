using System;
using Week3Library.CustomException;

namespace Week3Library.Model
{
    // Abstract base class for library items
    public abstract class Item
    {
        // Title field
        private string _title = string.Empty;
        // Publisher field
        private string _publisher = string.Empty;
        // Publication year field
        private int _publicationYear;

        // Title property with validation
        public string Title
        {
            get => _title;
            set => _title = ValidateTitle(value);
        }

        // Publisher property with validation
        public string Publisher
        {
            get => _publisher;
            set => _publisher = ValidatePublisher(value);
        }

        // Publication year property with validation
        public int PublicationYear
        {
            get => _publicationYear;
            set => _publicationYear = ValidatePublicationYear(value);
        }

        // Protected constructor
        protected Item(string title, string publisher, int publicationYear)
        {
            Title = title;
            Publisher = publisher;
            PublicationYear = publicationYear;
        }

        // Validate title
        protected virtual string ValidateTitle(string value)
        {
            value = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidItemDataException("Title cannot be null or empty.");
            }
            if (value.Length < 5)
            {
                throw new InvalidItemDataException("Title must be at least 5 characters long.");
            }
            if (!char.IsUpper(value[0]))
            {
                value = char.ToUpper(value[0]) + value[1..];
            }
            return value;
        }

        // Validate publisher
        protected virtual string ValidatePublisher(string value)
        {
            value = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidItemDataException("Publisher cannot be null or empty.");
            }
            if (value.Length < 6)
            {
                throw new InvalidItemDataException("Publisher must be at least 6 characters long.");
            }
            if (!char.IsUpper(value[0]))
            {
                value = char.ToUpper(value[0]) + value[1..];
            }
            return value;
        }

        // Validate publication year
        protected virtual int ValidatePublicationYear(int year)
        {
            if (year < 1000 || year > 9999)
            {
                throw new InvalidItemDataException("Publication year must be a valid four-digit year.");
            }
            return year;
        }

        // Show item details (virtual)
        public virtual void DisplayItems()
        {
            Console.WriteLine($"Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}");
        }
    }
}
