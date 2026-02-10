using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class Display
    {
        public void ShowBoard(Board board)
        {
            Console.Clear();
            char[] cells = board.GetCells();

            Console.WriteLine(" {0} | {1} | {2} ", cells[0], cells[1], cells[2]);
            Console.WriteLine("-----------");
            Console.WriteLine(" {0} | {1} | {2} ", cells[3], cells[4], cells[5]);
            Console.WriteLine("-----------");
            Console.WriteLine(" {0} | {1} | {2} ", cells[6], cells[7], cells[8]);
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void ShowTurn(Player player)
        {
            Console.WriteLine("It's {0} turn.", player.Symbol);
        }
    }
}
