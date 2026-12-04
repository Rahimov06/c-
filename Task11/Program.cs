using System;
using System.Collections.Generic;

namespace TransportSystem
{
  // Синфи абстрактии асосӣ
  abstract class Vehicle
  {
    public string Model { get; set; }
    public double FuelConsumptionPer100Km { get; set; }

    protected Vehicle(string model, double fuelConsumption)
    {
      Model = model;
      FuelConsumptionPer100Km = fuelConsumption;
    }

    public abstract void Move();
    public abstract double CalculateFuelCost(double distance, double fuelPrice);
  }

  class Car : Vehicle
  {
    public Car(string model, double fuelConsumption)
        : base(model, fuelConsumption) { }

    public override void Move()
    {
      Console.WriteLine($"Мошини сабукрави {Model} дар роҳи автомобилгард бо суръати баланд ҳаракат мекунад.");
    }

    public override double CalculateFuelCost(double distance, double fuelPrice)
    {
      double fuelUsed = (distance / 100.0) * FuelConsumptionPer100Km;
      return fuelUsed * fuelPrice;
    }
  }

  class Bus : Vehicle
  {
    public int PassengerCount { get; set; }

    public Bus(string model, double fuelConsumption, int passengerCount)
        : base(model, fuelConsumption)
    {
      PassengerCount = passengerCount;
    }

    public override void Move()
    {
      Console.WriteLine($"Автобуси {Model} бо {PassengerCount} мусофир дар хатсайри шаҳрӣ ҳаракат мекунад.");
    }

    public override double CalculateFuelCost(double distance, double fuelPrice)
    {
      double loadFactor = 1.0 + (PassengerCount * 0.005);
      double fuelUsed = (distance / 100.0) * FuelConsumptionPer100Km * loadFactor;
      return fuelUsed * fuelPrice;
    }
  }

  class Motorcycle : Vehicle
  {
    public Motorcycle(string model, double fuelConsumption)
        : base(model, fuelConsumption) { }

    public override void Move()
    {
      Console.WriteLine($"Мототсикли {Model} бо чолокӣ аз байни нақлиёт мегузарад.");
    }

    public override double CalculateFuelCost(double distance, double fuelPrice)
    {
      double fuelUsed = (distance / 100.0) * FuelConsumptionPer100Km;
      return fuelUsed * fuelPrice;
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.OutputEncoding = System.Text.Encoding.UTF8;

      double distance = 150.0;
      double fuelPrice = 10.5;

      List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota Camry", 8.5),
                new Bus("Mercedes-Benz Citaro", 25.0, 40),
                new Motorcycle("Yamaha MT-07", 4.2)
            };

      foreach (var vehicle in vehicles)
      {
        vehicle.Move();
        double cost = vehicle.CalculateFuelCost(distance, fuelPrice);
        Console.WriteLine($"Хароҷоти сӯзишворӣ барои {distance} км: {cost:F2} сомонӣ.\n");
      }
    }
  }
}

