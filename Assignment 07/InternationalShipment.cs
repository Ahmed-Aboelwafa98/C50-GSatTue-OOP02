using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Assignment_07
{
    internal class InternationalShipment : Shipment
    {
        public InternationalShipment(string trackingCode, string description, decimal weight,decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
     : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;  
            CustomsFee = customsFee;
        }

        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
                _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        
            
        }
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
    }
}
