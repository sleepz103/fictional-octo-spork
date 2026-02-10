using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class Player
    {
        public char Symbol { get; }
        public Player(char symbol)
        {
            Symbol = symbol;
        }
    }
}
