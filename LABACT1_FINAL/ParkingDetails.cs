using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABACT1_FINAL
{
    public class ParkingDetails
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int Hours { get; set; }
        public string Slot { get; set; }
        public string DiscountType { get; set; }
        public bool IsOccupied { get; set; }

        public ParkingDetails(string plate, string type, int hours, string slot, string discount)
        {
            PlateNumber = plate;
            VehicleType = type;
            Hours = hours;
            Slot = slot;
            DiscountType = discount;
            IsOccupied = true;
        }

        public double GetBaseRate()
        {
            if (VehicleType == "Car") return 50;
            if (VehicleType == "Motorcycle") return 30;
            if (VehicleType == "Van") return 70;
            return 0;
        }

        public double CalculateOvertime()
        {
            return Hours > 8 ? 30.00 : 0.00;
        }

        public double CalculateTotal()
        {
            double standardFee = GetBaseRate() * Hours;
            double serviceCharge = 20.00;
            double overtime = CalculateOvertime();
            double subtotal = standardFee + serviceCharge + overtime;

            if (DiscountType == "Senior Citizen")
            {
                return subtotal * 0.2;
            }

            if (DiscountType == "Employee")
            {
                return subtotal * 0.1;
            }

            return subtotal;
        }
    }
}
