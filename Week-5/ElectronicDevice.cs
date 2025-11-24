using System;

abstract class ElectronicDevice
{
    // Auto-properties initialized via constructor to avoid non-nullable warnings
    public string Brand { get; private set; }
    public double Price { get; private set; }

    public ElectronicDevice(string brand, double price)
    {
        Brand = brand ?? throw new ArgumentNullException(nameof(brand));
        Price = price;
    }

    public abstract void ShowInfo();
}
