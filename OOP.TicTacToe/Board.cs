using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class Board
    {
        private const int MIN_INPUT = 1;
        private const int MAX_INPUT = 9;
        private const int FIELD_SIZE = 9;
        private char[] _cells = new char[FIELD_SIZE];

        public Board()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i] = ' ';
            }
        }

        public bool IsCellAvailable(int position)
        {
            return _cells[position] == ' ';
        }

        public void PlaceSymbol(int position, char symbol)
        {
            if (position < MIN_INPUT || position > MAX_INPUT)
            {
                throw new Exception($"Input must be a number from {MIN_INPUT} to {MAX_INPUT}.");
            }
            if (!IsCellAvailable(position))
            {
                throw new Exception("This cell is already occupied. Please choose another one.");
            }
            _cells[position] = symbol;
        }

        public char[] GetCells()
        {
            return (char[])_cells.Clone();
        }
    }
}
