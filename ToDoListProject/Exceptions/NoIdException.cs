using System;

namespace ToDoListProject.Exceptions
{
    public class NoIdException : Exception
    {
        public NoIdException()
            : base("No matching ID was found.")
        {
        }

        public NoIdException(string message)
            : base(message)
        {
        }

        public NoIdException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
