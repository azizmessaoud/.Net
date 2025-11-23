using System;
using System.Collections.Generic;

namespace AM.ApplicationCore.Domain
{
    public class Staff : Passenger
    {
        public string Function { get; set; }
        public DateTime EmployementDate { get; set; }
        public float Salary { get; set; }

        public override string ToString()
        {
            return base.ToString() + $", Function: {Function}, Salary: {Salary}";
        }

        public override void PassengerType()
        {
            base.PassengerType();
            Console.WriteLine("and I'm a staff member");
        }
    }
}
