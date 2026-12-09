using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_07
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = _extraFee;
        }
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Extra fee cannot be negative.");
                }
                else
                    _extraFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
    }

}


