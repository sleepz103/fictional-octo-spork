using DP_Builder1;

internal class Program
{
    public static void Main(string[] args)
    {
        // Bad example
        // so many parameters, and their meaning is unknown
        BadHouse house1 = new BadHouse(true, true, false, false, true);
        house1.BuildBadHouse();
        
        // change in their order is barely noticeable
        BadHouse house2 = new BadHouse(true, true, true, true, true);
        house2.BuildBadHouse();

        Console.ReadLine();
    }
}