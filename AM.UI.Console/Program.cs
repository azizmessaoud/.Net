// MY NAME IS AZIZ MESSAOUD
using System;
using System.Linq;
using System.Collections.Generic;
using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Services;
using AM.ApplicationCore.Interfaces;

// .NET 8 top-level statements for AM.UI.Console

Console.WriteLine("================= AM AirportManagement Demo =================\n");

// PART 1 Tests
Console.WriteLine("--- PART 1: Domain Classes ---\n");

// 1) Create 3 Plane instances (unparameterized, parameterized, object initializer)
var planeUnparam = new Plane();
var planeParam = new Plane(PlaneType.Boing, 150, new DateTime(2015, 2, 3));
var planeInit = new Plane
{
    PlaneType = PlaneType.Airbus,
    Capacity = 250,
    ManufactureDate = new DateTime(2020, 11, 11)
};
Console.WriteLine($"Unparam Plane => {planeUnparam}");
Console.WriteLine($"Param Plane   => {planeParam}");
Console.WriteLine($"Init Plane    => {planeInit}\n");

// 2) Test Passenger CheckProfile (2 params and 3 params)
var passenger = new Passenger
{
    FirstName = "John",
    LastName = "Doe",
    EmailAddress = "john.doe@example.com",
    PassportNumber = "AB123456",
    BirthDate = new DateTime(1990, 1, 1),
    TelNumber = 12345678
};
Console.WriteLine("-- CheckProfile tests --");
Console.WriteLine($"CheckProfile(John, Doe) => {passenger.CheckProfile("John", "Doe")}");
Console.WriteLine($"CheckProfile(John, Doe, john.doe@example.com) => {passenger.CheckProfile("John", "Doe", "john.doe@example.com")}\n");

// 3) Test Polymorphism with PassengerType() for Passenger, Staff, and Traveller
Passenger p1 = new Passenger();
Passenger p2 = new Staff { FirstName = "Alice", LastName = "Smith", Function = "Hostess" };
Passenger p3 = new Traveller { FirstName = "Bob", LastName = "Brown", Nationality = "American" };
Console.WriteLine("-- Polymorphism PassengerType() --");
p1.PassengerType();
p2.PassengerType();
p3.PassengerType();
Console.WriteLine();

// PART 2 Tests
Console.WriteLine("--- PART 2: Services & Interfaces ---\n");

// 4) Create ServicesFlight and assign TestData.ListFlights
var service = new ServicesFlight
{
    Flights = TestData.ListFlights
};
Console.WriteLine($"Loaded flights: {service.Flights.Count}\n");

// 5) Test GetFlightDate (FOR loop) - for destination 'Tunis' (matches data)
Console.WriteLine("-- GetFlightDate (FOR) for destination 'Tunis' --");
var datesFor = service.GetFlightDate("Tunis");
foreach (var d in datesFor)
    Console.WriteLine($"  {d:yyyy-MM-dd HH:mm}");
Console.WriteLine();

// 6) Test GetFlightDatesv_2 (FOREACH) - for destination 'Tunis'
Console.WriteLine("-- GetFlightDatesv_2 (FOREACH) for destination 'Tunis' --");
var datesForeach = service.GetFlightDatesv_2("Tunis");
foreach (var d in datesForeach)
    Console.WriteLine($"  {d:yyyy-MM-dd HH:mm}");
Console.WriteLine();

// 7) Test GetFlights filter - Madrid flights by Departure
Console.WriteLine("-- GetFlights filter: Departure = 'Madrid' --");
var madridFlights = service.GetFlights("Departure", "Madrid");
foreach (var f in madridFlights)
    Console.WriteLine($"  {f}");
Console.WriteLine();

// 8) Test GetFlightDatesLINQ - for destination 'Tunis'
Console.WriteLine("-- GetFlightDatesLINQ for destination 'Tunis' --");
var datesLinq = service.GetFlightDatesLINQ("Tunis");
foreach (var d in datesLinq)
    Console.WriteLine($"  {d:yyyy-MM-dd HH:mm}");
Console.WriteLine();

// 9) Test ShowFlightDetails - Display flights for a plane
Console.WriteLine("-- ShowFlightDetails for first plane in TestData --");
var somePlane = TestData.ListPlanes.First();
service.ShowFlightDetails(somePlane);
Console.WriteLine();

// 10) Test ProgrammedFlightNumber - Flights in 7 days from 2022-01-01
Console.WriteLine("-- ProgrammedFlightNumber from 2022-01-01 (7 days) --");
int count = service.ProgrammedFlightNumber(new DateTime(2022, 1, 1));
Console.WriteLine($"  Count = {count}\n");

// 11) Test DurationAverage - Average duration to 'Tunis'
Console.WriteLine("-- DurationAverage to 'Tunis' --");
Console.WriteLine($"  Average = {service.DurationAverage("Tunis")}\n");

// 12) Test OrderedDurationFlights - Display sorted by duration
Console.WriteLine("-- OrderedDurationFlights (desc) --");
var ordered = service.OrderedDurationFlights();
foreach (var f in ordered)
    Console.WriteLine($"  Duration: {f.EstimatedDuration} => {f}");
Console.WriteLine();

// 13) Test SeniorTravellers - 3 oldest from first flight
Console.WriteLine("-- SeniorTravellers (first flight) --");
var firstFlight = service.Flights.First();
var seniors = service.SeniorTravellers(firstFlight);
foreach (var t in seniors)
    Console.WriteLine($"  {t.FirstName} {t.LastName} - {t.BirthDate:yyyy-MM-dd}");
Console.WriteLine();

// 14) Test DestinationGroupedFlights - Group by destination
Console.WriteLine("-- DestinationGroupedFlights (group and print) --");
service.DestinationGroupedFlights();
Console.WriteLine();

// 15) Test Delegates - FlightDetailsDelegate and DurationAverageDelegate
Console.WriteLine("-- Delegates (assigned in constructor) --");
if (service.FlightDetailsDelegate != null)
{
    Console.WriteLine("  Invoking FlightDetailsDelegate for first plane:");
    service.FlightDetailsDelegate(somePlane);
}
if (service.DurationAverageDelegate != null)
{
    Console.WriteLine("  Invoking DurationAverageDelegate for 'Tunis':");
    Console.WriteLine($"    Avg = {service.DurationAverageDelegate("Tunis")} ");
}
Console.WriteLine();

// 16) Test Lambda expressions - TestDelegatesWithLambda()
Console.WriteLine("-- TestDelegatesWithLambda() --");
service.TestDelegatesWithLambda();
Console.WriteLine();

// 17) Test Extension method - UpperFullName on a traveller
Console.WriteLine("-- Extension: PassengerExtension.UpperFullName --");
var travellerForExt = new Traveller { FirstName = "joHN", LastName = "doE" };
Console.WriteLine($"  UpperFullName: {travellerForExt.UpperFullName()}\n");

Console.WriteLine("================= END OF DEMO =================\n");
