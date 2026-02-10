using System;
using System.Collections.Generic;
using System.Text;

namespace OOP.TicTacToe
{
    public class PlayerUI
    {
        private const int MIN_INPUT = 1;
        private const int MAX_INPUT = 9;
        private int userInput;
        public int GetMove()
        {
            while (true)
            {
                try
                {
                    int userInput = int.Parse(Console.ReadLine());
                    if (userInput < MIN_INPUT || userInput > MAX_INPUT)
                    {
                        throw new Exception($"Input must be a number from {MIN_INPUT} to {MAX_INPUT}.");
                    }
                    return userInput;
                }
                catch (FormatException)
                {
                    Console.WriteLine($"Invalid input. Please enter a valid number from {MIN_INPUT} to {MAX_INPUT}.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
