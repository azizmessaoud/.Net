using System;
using System.Collections.Generic;

namespace AM.ApplicationCore.Domain
{
    public class Plane
    {
        public int PlaneId { get; set; }
        public PlaneType PlaneType { get; set; }
        public DateTime ManufactureDate { get; set; }
        public int Capacity { get; set; }
        public virtual List<Flight> Flights { get; set; }

        public Plane()
        {
            Flights = new List<Flight>();
        }

        public Plane(PlaneType pt, int capacity, DateTime date)
        {
            PlaneType = pt;
            Capacity = capacity;
            ManufactureDate = date;
            Flights = new List<Flight>();
        }

        public override string ToString()
        {
            return $"PlaneType: {PlaneType}, Capacity: {Capacity}, ManufactureDate: {ManufactureDate:yyyy-MM-dd}";
        }
    }
}
