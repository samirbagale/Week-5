class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }

    public override void DisplayInfo()
    {
        string carrierStatus = HasCarrier ? "Yes" : "No";
        Console.WriteLine($"Motorcycle Brand: {Brand}, Speed: {Speed} km/h, Carrier: {carrierStatus}");
    }
}
