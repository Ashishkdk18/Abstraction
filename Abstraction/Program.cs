class Program
{
    static void Main(string[] args)
    {
        Vehicle car = new Car();
        Vehicle bike = new Bike();

        Console.WriteLine("CAR:");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine("\nBIKE:");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
