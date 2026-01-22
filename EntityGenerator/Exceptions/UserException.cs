using System;
using System.Runtime.Serialization;

namespace EntityGenerator.Exceptions
{
    public class UserException : Exception
    {
        private UserException() : base() { }

        public UserException(string message) : base(message) { }

        public UserException(string message, Exception innerException) : base(message, innerException) { }

        private UserException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
