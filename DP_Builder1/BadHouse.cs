using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DesignPatterns.Builder
{
    public class BadHouse
    {
        private bool _walls;
        private bool _windows;
        private bool _doors;
        private bool _hasGarage;
        private bool _hasSwimPool;
        private bool _hasGarden;


        public BadHouse(bool walls,bool windows, bool doors, bool hasGarage, bool hasSwimPool, bool hasGarden)
        {
            _walls = walls;
            _windows = windows;
            _doors = doors;
            _hasGarage = hasGarage;
            _hasSwimPool = hasSwimPool;
            _hasGarden = hasGarden;
        }


        public void BuildBadHouse()
        {
            if (_windows)
            {
                Console.WriteLine("Windows are built.");
            }

            if (_doors)
            {
                Console.WriteLine("Doors are built.");
            }

            if (_hasGarage)
            {
                Console.WriteLine("Garage is built.");
            }

            if (_hasSwimPool)
            {
                Console.WriteLine("Swim pool is built.");
            }

            if (_hasGarden)
            {
                Console.WriteLine("Garden is built.");
            }

            Console.WriteLine("House has been built");
        }
    }
}
