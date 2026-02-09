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
            _woodHouseBuilder.BuildWalls();
            _woodHouseBuilder.BuildDoors();
            _woodHouseBuilder.BuildGarage();
            _woodHouseBuilder.BuildGarden();
            _woodHouseBuilder.BuildSwimPool();
            _woodHouseBuilder.BuildWindows();
        }

        public void BuildMinimalHouse()
        {
            _woodHouseBuilder.BuildWalls();
            _woodHouseBuilder.BuildDoors();

        }
    }
}
