using System;

namespace MarkUnit
{
    public class TestNotPassedException : Exception
    {
        public TestNotPassedException() { }

        public TestNotPassedException(string message) : base(message) { }
    }
}
