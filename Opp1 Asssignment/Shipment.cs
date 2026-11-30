using System;

namespace Opp1_Asssignment;

public struct Shipment
{
    // private 
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

    //  Properties 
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

    public double Weight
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

    public DeliveryAddress Destination { get; set; }

    
    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)(Weight * 5); }
    }

    //  Constructor 1 
    public Shipment(string trackingCode)
    {
        this.trackingCode = "UNKNOWN";
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = new DeliveryAddress("Unknown", "Unknown", 0);

        if (!string.IsNullOrWhiteSpace(trackingCode))
            this.trackingCode = trackingCode;
    }

    // Constructor 2
    public Shipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        this.trackingCode = "UNKNOWN";
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = destination;

        if (!string.IsNullOrWhiteSpace(trackingCode))
            this.trackingCode = trackingCode;
        if (!string.IsNullOrWhiteSpace(description))
            this.description = description;
        if (weight > 0)
            this.weight = weight;
        if (deliveryFee > 0)
            this.deliveryFee = deliveryFee;
    }

    //  Methods 
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            deliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}