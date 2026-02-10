using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAppDay3
{
    internal class Program
    {
   
            static void Main()
            {
                Customer customer = new Customer("Aarav Sharma", "98765-43210", 120);
                Vehicle vehicle = new Vehicle("Sedan");
                DateTime rideDate = new DateTime(2025, 11, 4);
                Ride ride = new Ride(customer, vehicle, rideDate, 15.8m);

                ride.PrintInvoice("priority-pickup", "fast-tag", "extra-luggage");
            Console.ReadLine();
            }
        }
    }
