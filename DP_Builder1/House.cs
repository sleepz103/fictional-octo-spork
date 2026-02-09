using System;
using System.Collections.Generic;
using System.Text;

namespace DP_Builder1
{
    public class House
    {
        public House() { }

        private string houseInfo = string.Empty;

        public string HouseInfo { get => houseInfo; set => houseInfo = value; }

        public void SetHouseInfo(string info)
        {
            HouseInfo = info;
        }
    }
}
