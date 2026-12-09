using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_07
{
    internal class Shipment
    {
        
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        private decimal _deliveryFee;
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
      : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress())
        {
        }
        public  Shipment(string trackingCode, string description, decimal weight, decimal deliverFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliverFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }
        
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
            Console.WriteLine($"Destination   : {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }

    }