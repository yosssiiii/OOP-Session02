using OOP_Session02.smart_delivery;

public class DeliveryCenter
{
    private string centerName;
    private Shipment[] shipments;
    private int count;

    public string CenterName
    {
        get { return centerName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Center name cannot be empty.");
            centerName = value;
        }
    }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
        shipments = new Shipment[20];
        count = 0;
    }

    public void AddShipment(Shipment shipment)
    {
        if (shipment == null)
        {
            Console.WriteLine("Invalid shipment.");
            return;
        }

        if (count >= shipments.Length)
        {
            Console.WriteLine("Delivery center is full (Max 20 shipments).");
            return;
        }

        shipments[count] = shipment;
        count++;
        Console.WriteLine("Shipment Added Successfully.");
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < count - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[count - 1] = null;
                count--;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"Delivery Center: {CenterName}");
        Console.WriteLine("==========================================");

        if (count == 0)
        {
            Console.WriteLine("No shipments available.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
            Console.WriteLine("------------------------------------------");
        }
    }
}