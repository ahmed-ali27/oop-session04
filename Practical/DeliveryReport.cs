
namespace OopS1.Practical
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine(
                $"Insurance Cost: {shipment.CalculateInsurance():F2} EGP"
            );
        }
    }
}
