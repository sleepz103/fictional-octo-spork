using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class Board
    {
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
            if (_cells[position] != ' ')
            {
                return false;
            }
            return true;
        }

        public void PlaceSymbol(int position, char symbol)
        {
            _cells[position] = symbol;
        }

        public char[] GetCells()
        {
            return (char[])_cells.Clone();
        }
    }
}
