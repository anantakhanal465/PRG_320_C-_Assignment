using System;

namespace Week3Library.CustomException
{
    // Exception for duplicate library items
    public class DuplicateItemException : Exception
    {
        // Constructor with error message
        public DuplicateItemException(string message) : base(message)
        {
        }

        // Constructor with error message and inner exception
        public DuplicateItemException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
