using System;
using System.Collections.Generic;
using Week_5;

class ElectronicsStore
{
    private readonly List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        if (device == null) throw new ArgumentNullException(nameof(device));
        devices.Add(device);
        Console.WriteLine("Device added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        if (device == null) throw new ArgumentNullException(nameof(device));
        if (devices.Remove(device))
            Console.WriteLine("Device removed from store.");
        else
            Console.WriteLine("Device not found in store.");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- Store Device List ---\n");

        foreach (var device in devices)
        {
            device.ShowInfo();

            // Downcast and call child-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
