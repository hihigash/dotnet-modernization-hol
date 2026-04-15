using System;

namespace LegacyReportApp.Helpers
{
    public class UserVisibleException : Exception
    {
        public UserVisibleException(string message) : base(message)
        {
        }
    }
}
