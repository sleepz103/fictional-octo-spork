using DP_Builder1;

internal class Program
{
    public static void Main(string[] args)
    {
        // Bad example
        // so many parameters, and their meaning is unknown
        House house1 = new House(true, true, false, false, true);
        house1.BuildHouse();
        
        // change in their order is barely noticeable
        House house2 = new House(true, true, true, true, true);
        house2.BuildHouse();

        Console.ReadLine();
    }
}