using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02.smart_delivery
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

       private decimal ExtraFee {

            get { return extraFee; }
            set
            {
                if (extraFee < 0)
                    throw new ArgumentOutOfRangeException("can't be zero ");
                extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination , decimal extrafee)  : base(trackingCode, description, weight, deliveryFee, destination)
        {
            extraFee = extrafee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
