
namespace OopS1.Practical
{
    internal abstract class Shipment
    {
        string trackingCode;
        string description;
        decimal weight;
        decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        // Abstract Property
        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            description = "unKnown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("unKnown", "unKnown", 0);
        }

        public Shipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public decimal UpdateWeight(decimal newWeight)
        {
            return Weight = newWeight;
        }

        public decimal UpdateWeight(decimal newWeight, decimal packagingWeight)
        {
            return Weight = newWeight + packagingWeight;
        }

        // Abstract Method
        public abstract void PrintShipment();
    }
}
