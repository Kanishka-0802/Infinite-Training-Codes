
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAppDay3
{
    internal class Vehicle


    {

        public string type;
        public decimal baseFare;
        public decimal perKmRate;

        public   Vehicle(string type)
        {
            this.type = type.ToLower();
            if (this.type == "hatchback")
            {
                baseFare = 100;
                perKmRate = 10;
            }
            else if (this.type == "sedan")
            {
                baseFare = 150;
                perKmRate = 25;
            }
            else if (this.type == "suv")
            {
                baseFare = 200;
                perKmRate = 35;
            }
            else
            {
                baseFare = 0;
                perKmRate = 0;
            }
        }
    }
}
