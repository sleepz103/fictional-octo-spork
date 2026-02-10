using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class GameController
    {
        private const int FIELD_SIZE = 9;
        private Player _player1;
        private Player _player2;
        private Board _board;
        private Display _display;
        private Player _currentPlayer;
        private PlayerUI _playerUI;

        public GameController() 
        {
            _player1 = new Player('X');
            _player2 = new Player('O');
            _board = new Board();
            _display = new Display();
            _playerUI = new PlayerUI();
            _currentPlayer = _player1;
        }

        public void StartGame()
        {
            bool validInput = false;

            while(true)
            {
                _display.ShowBoard(_board);
                while(!validInput)
                {
                    _display.ShowTurn(_currentPlayer);
                    int currentPlayerMove = _playerUI.GetMove() - 1;
                    if (_board.IsCellAvailable(currentPlayerMove))
                    {
                        _board.PlaceSymbol(currentPlayerMove, _currentPlayer.Symbol);
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Space already occupied. Choose different space.");
                    }
                }
                validInput = false;

                if (CheckWinner())
                {
                    _display.ShowBoard(_board);
                    _display.ShowMessage($"Player {_currentPlayer.Symbol} wins!");
                    break;
                }
                if (CheckDraw())
                {
                    _display.ShowBoard(_board);
                    _display.ShowMessage("It's a draw.");
                    break;
                }

                SwitchPlayer();

            }
        }

        public bool CheckWinner()
        {
            char[] cells = _board.GetCells();
            if ((cells[0] == cells[1] && cells[1] == cells[2] && cells[0] != ' ') ||
                (cells[3] == cells[4] && cells[4] == cells[5] && cells[3] != ' ') ||
                (cells[6] == cells[7] && cells[7] == cells[8] && cells[6] != ' ') ||
                (cells[0] == cells[3] && cells[3] == cells[6] && cells[0] != ' ') ||
                (cells[1] == cells[4] && cells[4] == cells[7] && cells[1] != ' ') ||
                (cells[2] == cells[5] && cells[5] == cells[8] && cells[2] != ' ') ||
                (cells[0] == cells[4] && cells[4] == cells[8] && cells[0] != ' ') ||
                (cells[2] == cells[4] && cells[4] == cells[6] && cells[2] != ' '))
            {
                return true;
            }
            else
            {
                return false;

            }
        }

        public bool CheckDraw()
        {
            int filledCells = 0;
            foreach (char cell in _board.GetCells())
            {
                if (cell != ' ')
                {
                    filledCells++;
                }
            }
            return filledCells == FIELD_SIZE;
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
