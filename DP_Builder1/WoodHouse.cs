using System;
using System.Collections.Generic;
using System.Text;

namespace DP_Builder1
{
    public class WoodHouse : IHouseBuilder
    {

        public WoodHouse()
        {
            _product = string.Empty;
        }


        private string _product;

        public void BuildWalls()
        {
            _product += "Wooden Walls are built.\n";
        }

        public void BuildDoors()
        {
            _product += "Wooden Doors are built.\n";
        }

        public void BuildGarage()
        {
            _product += "Wooden Garage like a shack is built.\n";
        }

        public void BuildGarden()
        {
            _product += "Garden with wooden pavement is built.\n";
        }

        public void BuildSwimPool()
        {
            _product += "A hole has been dug up and water was poured," +
                " in good distance from the house" +
                " so that it doesn't sponge moist.\n";
        }

        public void BuildWindows()
        {
            _product += "Wooden Windows are built.\n";
        }

        public void Reset()
        {
            _product = string.Empty;
        }

        public string GetProduct()
        {
            return _product;
        }
    }
}
