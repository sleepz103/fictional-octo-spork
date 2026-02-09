using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Builder
{
    public interface IHouseBuilder
    {
        public void Reset();
        public void BuildWalls();
        public void BuildWindows();
        public void BuildDoors();
        public void BuildGarage();
        public void BuildSwimPool();
        public void BuildGarden();
    }
}
