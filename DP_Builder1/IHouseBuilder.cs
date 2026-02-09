using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Builder
{
    public interface IHouseBuilder
    {
        public void Reset();
        public IHouseBuilder BuildWalls();
        public IHouseBuilder BuildWindows();
        public IHouseBuilder BuildDoors();
        public IHouseBuilder BuildGarage();
        public IHouseBuilder BuildSwimPool();
        public IHouseBuilder BuildGarden();
    }
}
