using System;
using System.Collections.Generic;
using System.Text;

namespace DP_Builder1
{
    public class WoodHouseBuilder : IHouseBuilder
    {

        private House _woodHouse;
        private StringBuilder _houseInfo;

        // Constructor initializes the product and
        // the StringBuilder for accumulating house information.
        public WoodHouseBuilder()
        {
            _woodHouse = new House();
            _houseInfo = new StringBuilder();
        }

        public void BuildWalls()
        {
            _houseInfo.AppendLine("Wooden Walls are built.");
        }

        public void BuildDoors()
        {
            _houseInfo.AppendLine("Wooden Doors are built.");
        }

        public void BuildGarage()
        {
            _houseInfo.AppendLine("Wooden Garage like a shack is built.");
        }

        public void BuildGarden()
        {
            _houseInfo.AppendLine("Garden with wooden pavement is built.");
        }

        public void BuildSwimPool()
        {
            _houseInfo.AppendLine("A hole has been dug up and water was poured," +
                " in good distance from the house" +
                " so that it doesn't sponge moist.");
        }

        public void BuildWindows()
        {
            _houseInfo.AppendLine("Wooden Windows are built.");
        }


        public void Reset()
        {
            _houseInfo.Clear();
            _woodHouse = new House();
        }

        // The String Builder accoumulates info and when it has all info
        // needed, it sets the info to the product and returns it.
        public House GetProduct()
        {
            _woodHouse.SetHouseInfo(_houseInfo.ToString());
            return _woodHouse;
        }
    }
}
