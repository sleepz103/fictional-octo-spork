using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class Player
    {

        private char _symbol;

        public char Symbol { get => _symbol; init => _symbol = value; }
        public Player(char symbol)
        {
            _symbol = symbol;
        }
    }
}
