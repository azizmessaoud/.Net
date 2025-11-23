using System;
using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Services
{
    public static class PassengerExtension
    {
        public static string UpperFullName(this Passenger passenger)
        {
            if (passenger == null)
                return string.Empty;

            string FormatName(string name)
            {
                if (string.IsNullOrWhiteSpace(name)) return string.Empty;
                name = name.Trim();
                if (name.Length == 1) return name.ToUpper();
                return char.ToUpper(name[0]) + name.Substring(1).ToLower();
            }

            string first = FormatName(passenger.FirstName);
            string last = FormatName(passenger.LastName);
            return string.Join(" ", new[] { first, last }).Trim();
        }
    }
}
