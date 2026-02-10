using System;
namespace RideAppDay3
{
    class Ride
    {
        public Customer customer;
        public Vehicle vehicle;
        public DateTime rideDate;
        public decimal distanceKm;

        public Ride(Customer customer, Vehicle vehicle, DateTime rideDate, decimal distanceKm)
        {
            this.customer = customer;
            this.vehicle = vehicle;
            this.rideDate = rideDate;
            this.distanceKm = distanceKm;
        }

        public void ComputeBill(out decimal subtotal, out decimal gst, out decimal total, params string[] addOns)
        {
            subtotal = vehicle.baseFare + (vehicle.perKmRate * distanceKm);
            subtotal += Pricing.AddOnsCost(addOns);

            if (Pricing.TryGetWeekendSurcharge(rideDate, out decimal surchargePercent))
            {
                subtotal += subtotal * surchargePercent / 100;
            }

            gst = Pricing.CalculateGST(subtotal);
            total = subtotal + gst;

            decimal couponAmount = 50;
            if (Pricing.TryApplyCoupon_ByValue(total, couponAmount))
            {
                Pricing.ApplyCoupon_ByRef(ref total, couponAmount);
            }

            Pricing.RedeemLoyalty(ref customer.loyaltyPoints, ref total);

            decimal.TryParse("invalid", out _);
        }

        public void PrintInvoice(params string[] addOns)
        {
            ComputeBill(out decimal subtotal, out decimal gst, out decimal total, addOns);

            Console.WriteLine("========== RideEasy Invoice ==========");
            Console.WriteLine("\n");
            Console.WriteLine($"Date: {rideDate:dd-MMM-yyyy (dddd)}");
            Console.WriteLine($"Customer: {customer.name}");
            Console.WriteLine($"Contact: {customer.contact}");
            Console.WriteLine($"Vehicle: {vehicle.type.ToUpper()}");
            Console.WriteLine($"Distance: {distanceKm} km");
            Console.WriteLine($"Add-ons: {string.Join(", ", addOns)}");
            Console.WriteLine("\n");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Subtotal: {subtotal:F2}");
            Console.WriteLine($"GST (18%): {gst:F2}");
            Console.WriteLine($"Total (before): {subtotal + gst:F2}");
            Console.WriteLine($"Coupon Applied: 50.00");
            Console.WriteLine("\n");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Final Payable: {total:F2}");
            Console.WriteLine($"Remaining Loyalty Points: {customer.loyaltyPoints}");
            Console.WriteLine("\n");
            Console.WriteLine("======================================");
        }
    }
}
