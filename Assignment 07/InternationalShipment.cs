using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Assignment_07
{
    internal class InternationalShipment : ExpressShipment
    {
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public string DestinationCountry
        {
            get => DestinationCountry;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Destination country cannot be null or whitespace.");
                }
                DestinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get => CustomsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                CustomsFee = value;
            }
            
        }
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
    }
}
