using System;
using System.Collections.Generic;
using AM.ApplicationCore.Domain;

namespace AM.ApplicationCore.Interfaces
{
    public interface IServicesFlight
    {
        IList<DateTime> GetFlightDate(string destination);
        IList<DateTime> GetFlightDatesv_2(string destination);
        List<Flight> GetFlights(string filterType, string filterValue);
        IList<DateTime> GetFlightDatesLINQ(string destination);
        void ShowFlightDetails(Plane plane);
        int ProgrammedFlightNumber(DateTime startDate);
        double DurationAverage(string destination);
        IList<Flight> OrderedDurationFlights();
        IList<Traveller> SeniorTravellers(Flight flight);
    }
}
