using System;
using System.Collections.Generic;
using System.Linq;

namespace AM.ApplicationCore.Domain
{
    public static class TestData
    {
        public static List<Plane> ListPlanes { get; set; }
        public static List<Flight> ListFlights { get; set; }

        static TestData()
        {
            // Planes
            var plane1 = new Plane(PlaneType.Boing, 150, new DateTime(2015, 2, 3));
            var plane2 = new Plane(PlaneType.Airbus, 250, new DateTime(2020, 11, 11));
            var plane3 = new Plane(PlaneType.Boing, 180, new DateTime(2018, 6, 1)); // extra for testing if needed

            ListPlanes = new List<Plane> { plane1, plane2, plane3 };

            // Staff
            var captain = new Staff
            {
                FirstName = "captain",
                LastName = "captain",
                EmailAddress = "Captain.captain@gmail.com",
                BirthDate = new DateTime(1965, 1, 1),
                EmployementDate = new DateTime(1999, 1, 1),
                Salary = 99999,
                Function = "Pilot"
            };

            var hostess1 = new Staff
            {
                FirstName = "hostess1",
                LastName = "hostess1",
                EmailAddress = "hostess1.hostess1@gmail.com",
                BirthDate = new DateTime(1995, 1, 1),
                Salary = 999,
                Function = "Hostess"
            };

            var hostess2 = new Staff
            {
                FirstName = "hostess2",
                LastName = "hostess2",
                EmailAddress = "hostess2.hostess2@gmail.com",
                BirthDate = new DateTime(1996, 1, 1),
                Salary = 999,
                Function = "Hostess"
            };

            // Travellers
            var traveller1 = new Traveller { FirstName = "Traveller1", BirthDate = new DateTime(1980, 1, 1), Nationality = "American" };
            var traveller2 = new Traveller { FirstName = "Traveller2", BirthDate = new DateTime(1981, 1, 1), Nationality = "French" };
            var traveller3 = new Traveller { FirstName = "Traveller3", BirthDate = new DateTime(1982, 1, 1), Nationality = "Tunisian" };
            var traveller4 = new Traveller { FirstName = "Traveller4", BirthDate = new DateTime(1983, 1, 1), Nationality = "American" };
            var traveller5 = new Traveller { FirstName = "Traveller5", BirthDate = new DateTime(1984, 1, 1), Nationality = "Spanish" };

            // Flights (6 flights)
            var f1 = new Flight
            {
                FlightDate = new DateTime(2022, 1, 1, 15, 10, 0),
                Departure = "Paris",
                Destination = "Tunis",
                EstimatedDuration = 110,
                Plane = plane2,
            };
            f1.Passengers.AddRange(new List<Passenger> { traveller1, traveller2, traveller3, traveller4, traveller5, captain, hostess1, hostess2 });

            var f2 = new Flight
            {
                FlightDate = new DateTime(2022, 1, 2, 21, 10, 0),
                Departure = "Paris",
                Destination = "Tunis",
                EstimatedDuration = 105,
                Plane = plane1
            };

            var f3 = new Flight
            {
                FlightDate = new DateTime(2022, 1, 3, 5, 10, 0),
                Departure = "Paris",
                Destination = "Tunis",
                EstimatedDuration = 100,
                Plane = plane1
            };

            var f4 = new Flight
            {
                FlightDate = new DateTime(2022, 1, 4, 6, 10, 0),
                Departure = "Madrid",
                Destination = "Tunis",
                EstimatedDuration = 130,
                Plane = plane1
            };

            var f5 = new Flight
            {
                FlightDate = new DateTime(2022, 1, 5, 17, 10, 0),
                Departure = "Madrid",
                Destination = "Tunis",
                EstimatedDuration = 105,
                Plane = plane1
            };

            var f6 = new Flight
            {
                FlightDate = new DateTime(2022, 1, 6, 20, 10, 0),
                Departure = "Lisbonne",
                Destination = "Tunis",
                EstimatedDuration = 200,
                Plane = plane2
            };

            ListFlights = new List<Flight> { f1, f2, f3, f4, f5, f6 };

            // Link flights to planes
            plane1.Flights.AddRange(new[] { f2, f3, f4, f5 });
            plane2.Flights.AddRange(new[] { f1, f6 });
        }
    }
}
