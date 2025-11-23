using System;
using System.Collections.Generic;

namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        public string PassportNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public int TelNumber { get; set; }
        public string EmailAddress { get; set; }
        public virtual List<Flight> Flights { get; set; } = new List<Flight>();

        public override string ToString()
        {
            return $"PassportNumber: {PassportNumber}, FirstName: {FirstName}, LastName: {LastName}, BirthDate: {BirthDate:yyyy-MM-dd}, TelNumber: {TelNumber}, EmailAddress: {EmailAddress}";
        }

        public virtual void PassengerType()
        {
            Console.WriteLine("I am a Passenger");
        }

        public bool CheckProfile(string firstName, string lastName)
        {
            return string.Equals(FirstName, firstName, StringComparison.OrdinalIgnoreCase)
                && string.Equals(LastName, lastName, StringComparison.OrdinalIgnoreCase);
        }

        public bool CheckProfile(string firstName, string lastName, string email = null)
        {
            bool nameMatches = CheckProfile(firstName, lastName);
            if (email == null)
                return nameMatches;
            return nameMatches && string.Equals(EmailAddress, email, StringComparison.OrdinalIgnoreCase);
        }
    }
}
