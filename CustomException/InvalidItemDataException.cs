using System;

namespace Week3Library.CustomException
{
    // Exception for invalid item data
    public class InvalidItemDataException : Exception
    {
        // Constructor with error message
        public InvalidItemDataException(string message) : base(message)
        {
        }

        // Constructor with error message and inner exception
        public InvalidItemDataException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
