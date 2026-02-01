using System;
using Week3Library.CustomException;
using Week3Library.Interface;
using Week3Library.Utilities;

namespace Week3Library.Model
{
    // Newspaper item derived from LibraryItemBase
    public class Newspaper : LibraryItemBase
    {
        // Editor name
        private string _editor = string.Empty;

        // Editor property with validation
        public string Editor
        {
            get => _editor;
            set => _editor = ValidateEditor(value);
        }

        // Constructor with editor
        public Newspaper(string title, string publisher, int publicationYear, string editor)
            : base(title, publisher, publicationYear)
        {
            Editor = editor;
        }

        // Validate editor name
        private string ValidateEditor(string value)
        {
            value = value?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidItemDataException("Editor cannot be null or empty.");
            }
            if (value.Length < 5)
            {
                throw new InvalidItemDataException("Editor must be at least 5 characters long.");
            }
            if (!char.IsUpper(value[0]))
            {
                value = char.ToUpper(value[0]) + value[1..];
            }
            return value;
        }

        // Show newspaper details
        public override void DisplayInfo()
        {
            Helper.TypeWrite($"[Newspaper] Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}, Editor: {Editor}");
        }
    }
}
