using System;

namespace Week3Library.Interface
{
    public interface ILibraryItem
    {
        // Title of the item
        string Title { get; set; }
        // Publisher name
        string Publisher { get; set; }
        // Year published
        int PublicationYear { get; set; }

        // Show item details
        void DisplayInfo();
    }
}
