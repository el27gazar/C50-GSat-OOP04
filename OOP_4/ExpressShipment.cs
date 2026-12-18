using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_4
{
        public class ExpressShipment : Shipment, ITrackable, IInsurable
        {
            private decimal extraFee;

            public ExpressShipment(string trackingCode, string description, double weight,
                                   decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value > 0)
                        extraFee = value;
                }
            }

            public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5) + ExtraFee;

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }

            public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

            public decimal CalculateInsurance() => EstimatedCost * 0.08m;
        }

        // public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;
    }

