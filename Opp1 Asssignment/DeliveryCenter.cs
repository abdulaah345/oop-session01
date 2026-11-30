using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Opp1_Asssignment;

public struct DeliveryCenter
{
    private Shipment[] shipments;
    private int count;

    public DeliveryCenter(int capacity)
    {
        shipments = new Shipment[capacity];
        count = 0;
    }

    public int Count => count;

    // Integer indexer
    public Shipment this[int index]
    {
        get
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
                return shipments[index];
            return default;
        }
        set
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    // String indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            if (shipments != null)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
            }
            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipments == null || count >= shipments.Length)
            return false;

        shipments[count] = shipment;
        count++;
        return true;
    }
}