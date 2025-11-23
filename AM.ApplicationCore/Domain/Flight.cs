using System;
using System.Collections.Generic;

namespace AM.ApplicationCore.Domain
{
    public class Flight
    {
        public int FlightId { get; set; }
        public DateTime FlightDate { get; set; }
        public int EstimatedDuration { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public string Departure { get; set; }
        public string Destination { get; set; }
        public virtual List<Passenger> Passengers { get; set; }
        public virtual Plane Plane { get; set; }

        public Flight()
        {
            Passengers = new List<Passenger>();
        }

        public override string ToString()
        {
            return $"FlightDate: {FlightDate:yyyy-MM-dd HH:mm}, Departure: {Departure}, Destination: {Destination}, EstimatedDuration: {EstimatedDuration} minutes";
        }
    }
}
