using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Builder
{
    public class House
    {
        private bool _hasWalls;
        private bool _hasDoors;
        private bool _hasGarage;
        private bool _hasGarden;
        private bool _hasSwimPool;
        private bool _hasWindows;

        public House()
        {
            
        }

        public void SetHasWalls(bool hasWalls)
        {
            _hasWalls = hasWalls;
        }

        public void SetHasDoors(bool hasDoors)
        {
            _hasDoors = hasDoors;
        }

        public void SetHasGarage(bool hasGarage)
        {
            _hasGarage = hasGarage;
        }

        public void SetHasGarden(bool hasGarden)
        {
            _hasGarden = hasGarden;
        }

        public void SetHasSwimPool(bool hasSwimPool)
        {
            _hasSwimPool = hasSwimPool;
        }

        public void SetHasWindows(bool hasWindows)
        {
            _hasWindows = hasWindows;
        }

        public string HouseInfo
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("House info:");
                sb.AppendLine($"Has walls: {_hasWalls}");
                sb.AppendLine($"Has doors: {_hasDoors}");
                sb.AppendLine($"Has garage: {_hasGarage}");
                sb.AppendLine($"Has garden: {_hasGarden}");
                sb.AppendLine($"Has swim pool: {_hasSwimPool}");
                sb.AppendLine($"Has windows: {_hasWindows}");
                return sb.ToString();
            }
        }
    }
}
