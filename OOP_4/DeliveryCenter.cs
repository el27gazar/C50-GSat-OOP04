using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_4
{
    public class DeliveryCenter
    {

        public DeliveryCenter()
        {

        }
        public Driver driver { get; set; }
        private const int shipmentCount = 20;
        public string CenterName { get; set; }

        private Shipment[] shipments = new Shipment[shipmentCount];

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                else
                {
                    return default;
                }
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = default;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            //print center name
            Console.WriteLine($"Delivery Center: {CenterName}");
       
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("--------------------");
                    
                }
            }
            Console.WriteLine("EL Gazar $$");
        }
        public bool ReplaceShipment(string trackingCode, Shipment newShipment)
        {
            if (newShipment == null)
            {
                return false;
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = newShipment;
                    return true;
                }
            }
            return false;
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in shipments)
            {
                if (s is ITrackable t)
                    Console.WriteLine(t.GetTrackingStatus());
            }
        }
    }
}
