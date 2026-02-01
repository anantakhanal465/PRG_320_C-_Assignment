using System;

namespace Week3Library.CustomException
{
    // Exception for duplicate entries
    public class DuplicateEntryException : Exception
    {
        // Constructor with error message
        public DuplicateEntryException(string message) : base(message)
        {
        }

        // Constructor with error message and inner exception
        public DuplicateEntryException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
