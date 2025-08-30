using System;

class Vehicle
{
    
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    public Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }

    public virtual void DisplayDetails()
    {
        Console.WriteLine($"Vehicle: {Year} {Make} {Model}");
    }
}

class Truck : Vehicle
{
    public double LoadCapacity { get; set; }  

    public Truck(string make, string model, int year, double loadCapacity)
        : base(make, model, year)
    {
        LoadCapacity = loadCapacity;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"Truck: {Year} {Make} {Model}, Load Capacity: {LoadCapacity} tons");
    }
}

class Bus : Vehicle
{
    public int SeatingCapacity { get; set; }

    public Bus(string make, string model, int year, int seatingCapacity)
        : base(make, model, year)
    {
        SeatingCapacity = seatingCapacity;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"Bus: {Year} {Make} {Model}, Seating Capacity: {SeatingCapacity} passengers");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Truck truck1 = new Truck("Volvo", "FH16", 2020, 25);
        Bus bus1 = new Bus("Mercedes", "Sprinter", 2021, 40);

        
        truck1.DisplayDetails();
        bus1.DisplayDetails();

        Console.ReadLine();
    }
}
