using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Builder
{
    public class Director
    {
        private IHouseBuilder _woodHouseBuilder;
        public Director(IHouseBuilder woodHouseBuilder)
        {
            _woodHouseBuilder = woodHouseBuilder;
        }


        public void BuildFullFeaturedHouse()
        {
            _woodHouseBuilder
                .BuildWalls()
                .BuildDoors()
                .BuildGarage()
                .BuildGarden()
                .BuildSwimPool()
                .BuildWindows();
        }

        public void BuildMinimalHouse()
        {
            _woodHouseBuilder
                .BuildWalls()
                .BuildDoors();

        }
    }
}
