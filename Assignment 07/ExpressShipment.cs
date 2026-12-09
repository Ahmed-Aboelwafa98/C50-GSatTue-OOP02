using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_07
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
            ExtreFee = ExtreFee;
        }

        public decimal ExtreFee
        {
            get { return ExtreFee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Extra fee cannot be negative.");
                }
                else
                    ExtreFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtreFee;
    }
}


