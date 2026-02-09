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

        public IHouseBuilder BuildWalls()
        {
            _woodHouse.SetHasWalls(true);
            Console.WriteLine("Wooden Walls are built.");
            return this;
        }

        public IHouseBuilder BuildDoors()
        {
            _woodHouse.SetHasDoors(true);
            Console.WriteLine("Wooden Doors are built.");
            return this;
        }

        public IHouseBuilder BuildGarage()
        {
            _woodHouse.SetHasGarage(true);
            Console.WriteLine("Garage is built.");
            return this;
        }

        public IHouseBuilder BuildGarden()
        {
            _woodHouse.SetHasGarden(true);
            Console.WriteLine("Garden with wooden pavement is built.");
            return this;
        }

        public IHouseBuilder BuildSwimPool()
        {
            _woodHouse.SetHasSwimPool(true);
            Console.WriteLine(
            "A hole has been dug up and water was poured," +
                " in good distance from the house" +
                " so that it doesn't sponge moist.");
            return this;
        }

        public IHouseBuilder BuildWindows()
        {
            _woodHouse.SetHasWindows(true);
            Console.WriteLine("Wooden Windows are built.");
            return this;
        }


        public void Reset()
        {
            _woodHouse = new House();
        }

        public House GetProduct()
        {
            House result = _woodHouse;
            Reset();
            return _woodHouse;
        }
    }
}
