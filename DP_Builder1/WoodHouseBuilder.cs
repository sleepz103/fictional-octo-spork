using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Builder
{
    public class WoodHouseBuilder : IHouseBuilder
    {

        private House _woodHouse;

        public WoodHouseBuilder()
        {
            _woodHouse = new House();
        }

        public void BuildWalls()
        {
            _woodHouse.SetHasWalls(true);
            Console.WriteLine("Wooden Walls are built.");
        }

        public void BuildDoors()
        {
            _woodHouse.SetHasDoors(true);
            Console.WriteLine("Wooden Doors are built.");
        }

        public void BuildGarage()
        {
            _woodHouse.SetHasGarage(true);
            Console.WriteLine("Garage is built.");
        }

        public void BuildGarden()
        {
            _woodHouse.SetHasGarden(true);
            Console.WriteLine("Garden with wooden pavement is built.");
        }

        public void BuildSwimPool()
        {
            _woodHouse.SetHasSwimPool(true);
            Console.WriteLine(
            "A hole has been dug up and water was poured," +
                " in good distance from the house" +
                " so that it doesn't sponge moist.");
        }

        public void BuildWindows()
        {
            _woodHouse.SetHasWindows(true);
            Console.WriteLine("Wooden Windows are built.");
        }


        public void Reset()
        {
            _woodHouse = new House();
        }

        // The String Builder accoumulates info and when it has all info
        // needed, it sets the info to the product and returns it.
        public House GetProduct()
        {
            Reset();
            _woodHouse.SetHouseInfo(_houseInfo.ToString());
            return _woodHouse;
        }
    }
}
