using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class GameController
    {
        private Player _player1;
        private Player _player2;
        private Board _board;
        private Display _display;
        private Player _currentPlayer;

        public GameController() 
        {
            _player1 = new Player('X');
            _player2 = new Player('O');
            _board = new Board();
            _display = new Display();
            _currentPlayer = _player1;
        }

        public void StartGame()
        {

        }

        public bool CheckWinner()
        {

        }

        public bool CheckDraw()
        {

        }

        public void SwitchPlayer()
        {
            if (_currentPlayer == _player1)
            {
                _currentPlayer = _player2;
            }
            else
            {
                _currentPlayer = _player1;
            }
        }

    }
}
