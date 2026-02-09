using DesignPatterns.Builder;

internal class Program
{
    public static void Main(string[] args)
    {
        // Bad example
        Console.WriteLine("Bad example");
        // so many parameters, and their meaning is unknown
        BadHouse house1 = new BadHouse(true, true, false, false, true);
        house1.BuildBadHouse();
        
        // change in their order is barely noticeable
        BadHouse house2 = new BadHouse(true, true, true, true, true);
        house2.BuildBadHouse();

        // Better example
        Console.WriteLine("Better example");
        WoodHouseBuilder woodBuilder = new WoodHouseBuilder();
        var director = new Director(woodBuilder);

        director.BuildFullFeaturedHouse();
        House luxuryWoodHouse = woodBuilder.GetProduct();
        Console.WriteLine(luxuryWoodHouse.HouseInfo);

        director.BuildMinimalHouse();
        House minimalHouse = woodBuilder.GetProduct();
        Console.WriteLine(minimalHouse.HouseInfo);

        Console.ReadKey();
    }
}