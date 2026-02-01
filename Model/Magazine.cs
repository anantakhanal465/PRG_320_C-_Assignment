using System;
using Week3Library.CustomException;
using Week3Library.Interface;
using Week3Library.Utilities;

namespace Week3Library.Model
{
    // Magazine item derived from LibraryItemBase
    public class Magazine : LibraryItemBase
    {
        // Issue number
        private int _issueNumber;

        // Issue number property with validation
        public int IssueNumber
        {
            get => _issueNumber;
            set => _issueNumber = ValidateIssueNumber(value);
        }

        // Constructor with issue number
        public Magazine(string title, string publisher, int publicationYear, int issueNumber)
            : base(title, publisher, publicationYear)
        {
            IssueNumber = issueNumber;
        }

        // Validate issue number
        private int ValidateIssueNumber(int value)
        {
            if (value <= 0)
            {
                throw new InvalidItemDataException("Issue number must be a positive integer.");
            }
            return value;
        }

        // Show magazine details
        public override void DisplayInfo()
        {
            Helper.TypeWrite($"[Magazine] Title: {Title}, Publisher: {Publisher}, Year: {PublicationYear}, Issue: {IssueNumber}");
        }
    }
}
