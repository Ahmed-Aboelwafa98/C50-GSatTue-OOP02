using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_07
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;


        public DeliveryAddress()
        {

        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            string City;
            string Street;
            int BuildingNumber;
        }

        public override string ToString()
        {
            return $"City: {City}\n Street: {Street}\n Building Number: {BuildingNumber}";
        }
        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street} {City}";
        }
    }
}
