using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_4
{
    public abstract class Shipment
    {
        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.Destination = new DeliveryAddress();
        }
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.Destination = destination;
        }
        private string trackingCode = string.Empty;
        private string description = string.Empty;
        private double weight = 0;
        private decimal deliveryFee = 0;
        public DeliveryAddress Destination { get; set; }
      
               
        
       

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    trackingCode = value;
                }

            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
       
        
        public double WeightUpdate(double newWeight)
        {
            if (newWeight > 0)
            {
                Console.WriteLine($"Original Weight: {weight}");
                weight = newWeight;
                Console.WriteLine($"New Weight: {weight}");
                Console.WriteLine("Weight updated successfully.");
            }
            return weight;
        }
        //Updates the shipment weight after adding the extra packing weight.
        public double WeightUpdate( double extraPackingWeight,out string updateOldWeight)
        {
            if ( extraPackingWeight >= 0)
            {
                Console.WriteLine($"Original Weight: {weight}");
                weight += extraPackingWeight;
                Console.WriteLine($"New Weight after adding extra packing: {weight}");
                updateOldWeight = "Weight updated successfully.";
            }
            else
            {
                updateOldWeight = "Invalid extra packing weight. Weight not updated.";
            }
            return weight;


        }
    }
}
