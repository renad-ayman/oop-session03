using System;

namespace OOP_3rd_Assignment
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination,
            string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Invalid country.");

            if (customsFee < 0)
                throw new ArgumentException("Invalid customs fee.");

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            Console.WriteLine("Tracking Code        : " + TrackingCode);
            Console.WriteLine("Description          : " + Description);
            Console.WriteLine("Weight               : " + Weight + " KG");
            Console.WriteLine("Delivery Fee         : " + DeliveryFee + " EGP");
            Console.WriteLine("Destination Country  : " + DestinationCountry);
            Console.WriteLine("Customs Fee          : " + CustomsFee + " EGP");
            Console.WriteLine("Estimated Cost       : " + EstimatedCost + " EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report for " + TrackingCode);
            Console.WriteLine("Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
        }
    }
}