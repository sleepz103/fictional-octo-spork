using System;
using System.Collections.Generic;
using System.Text;

namespace DP_Builder1
{
    public class Director
    {
        private WoodHouseBuilder _woodHouseBuilder;
        public Director(WoodHouseBuilder woodHouseBuilder)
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
