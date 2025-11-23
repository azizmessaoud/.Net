using System;
using System.Collections.Generic;
using System.Linq;
using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;

namespace AM.ApplicationCore.Services
{
    public class ServicesFlight : IServicesFlight
    {
        // Public property per confirmation
        public List<Flight> Flights { get; set; }

        // Delegates (per Prompt 10)
        public delegate void FlightDetailsDel(Plane plane);
        public delegate double DurationAverageDel(string destination);

        public FlightDetailsDel FlightDetailsDelegate { get; set; }
        public DurationAverageDel DurationAverageDelegate { get; set; }

        public ServicesFlight()
        {
            Flights = new List<Flight>();
            // Initialize delegates to methods
            FlightDetailsDelegate = ShowFlightDetails;
            DurationAverageDelegate = DurationAverage;
        }

        // Part 1 - Loops
        public IList<DateTime> GetFlightDate(string destination)
        {
            var result = new List<DateTime>();
            for (int i = 0; i < Flights.Count; i++)
            {
                if (Flights[i].Destination == destination)
                {
                    result.Add(Flights[i].FlightDate);
                }
            }
            return result;
        }

        public IList<DateTime> GetFlightDatesv_2(string destination)
        {
            IList<DateTime> result = new List<DateTime>();
            foreach (var flight in Flights)
            {
                if (flight.Destination == destination)
                {
                    result.Add(flight.FlightDate);
                }
            }
            return result;
        }

        public List<Flight> GetFlights(string filterType, string filterValue)
        {
            var result = new List<Flight>();
            foreach (var flight in Flights)
            {
                switch (filterType)
                {
                    case "Destination":
                        if (flight.Destination == filterValue)
                            result.Add(flight);
                        break;
                    case "Departure":
                        if (flight.Departure == filterValue)
                            result.Add(flight);
                        break;
                    case "EstimatedDuration":
                        if (int.TryParse(filterValue, out int dur) && flight.EstimatedDuration == dur)
                            result.Add(flight);
                        break;
                    case "FlightDate":
                        if (DateTime.TryParse(filterValue, out DateTime dt))
                        {
                            if (flight.FlightDate.Date == dt.Date)
                                result.Add(flight);
                        }
                        else
                        {
                            // fallback to string comparison in yyyy-MM-dd
                            if (flight.FlightDate.ToString("yyyy-MM-dd") == filterValue)
                                result.Add(flight);
                        }
                        break;
                }
            }
            return result;
        }

        // Part 2 - LINQ (query syntax)
        public IList<DateTime> GetFlightDatesLINQ(string destination)
        {
            var query = from f in Flights
                        where f.Destination == destination
                        select f.FlightDate;
            return query.ToList();
        }

        public void ShowFlightDetails(Plane plane)
        {
            var query = from f in Flights
                        where f.Plane == plane
                        select new { f.FlightDate, f.Destination };
            foreach (var item in query)
            {
                Console.WriteLine($"Flight Date: {item.FlightDate:yyyy-MM-dd HH:mm} - Destination: {item.Destination}");
            }
        }

        public int ProgrammedFlightNumber(DateTime startDate)
        {
            DateTime endDate = startDate.AddDays(7);
            int count = (from f in Flights
                         where f.FlightDate >= startDate && f.FlightDate <= endDate
                         select f).Count();
            return count;
        }

        public double DurationAverage(string destination)
        {
            var durations = from f in Flights
                            where f.Destination == destination
                            select f.EstimatedDuration;
            return durations.Any() ? durations.Average() : 0d;
        }

        public IList<Flight> OrderedDurationFlights()
        {
            return Flights
                .OrderByDescending(f => f.EstimatedDuration)
                .ToList();
        }

        public IList<Traveller> SeniorTravellers(Flight flight)
        {
            if (flight == null) return new List<Traveller>();

            return flight.Passengers
                .OfType<Traveller>()
                .OrderBy(p => p.BirthDate) // oldest first
                .Take(3)
                .ToList();
        }

        // Part 3 - Delegates & Lambda & Method Syntax helpers
        public void TestDelegatesWithLambda()
        {
            // Lambda for FlightDetailsDel
            FlightDetailsDel flightDetailsLambda = (Plane pl) =>
            {
                var details = Flights
                    .Where(fl => fl.Plane == pl)
                    .Select(fl => new { fl.FlightDate, fl.Destination });
                foreach (var d in details)
                {
                    Console.WriteLine($"[Lambda] Flight Date: {d.FlightDate:yyyy-MM-dd HH:mm} - Destination: {d.Destination}");
                }
            };

            // Lambda for DurationAverageDel
            DurationAverageDel durationAvgLambda = (string dest) =>
            {
                var destFlights = Flights.Where(f => f.Destination == dest).Select(f => f.EstimatedDuration);
                return destFlights.Any() ? destFlights.Average() : 0d;
            };

            // Try invoking with available data if any (safe guards)
            var anyPlane = Flights.FirstOrDefault()?.Plane;
            if (anyPlane != null)
            {
                Console.WriteLine("--- Testing FlightDetailsDel Lambda ---");
                flightDetailsLambda(anyPlane);
            }

            Console.WriteLine("--- Testing DurationAverageDel Lambda ---");
            Console.WriteLine($"Average duration (lambda) to first destination: {durationAvgLambda(Flights.FirstOrDefault()?.Destination)}");
        }

        // Method syntax version of dates retrieval (not in interface, helper/demo)
        public IList<DateTime> GetFlightDatesLinqMethod(string destination)
        {
            return Flights
                .Where(f => f.Destination == destination)
                .Select(f => f.FlightDate)
                .ToList();
        }

        public void DestinationGroupedFlights()
        {
            var groups = from f in Flights
                         group f by f.Destination into g
                         select new { Destination = g.Key, Flights = g };

            foreach (var grp in groups)
            {
                Console.WriteLine($"Destination: {grp.Destination}");
                foreach (var fl in grp.Flights)
                {
                    Console.WriteLine($"  - {fl.FlightDate:yyyy-MM-dd HH:mm}");
                }
            }
        }
    }
}
