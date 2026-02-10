namespace OOP.TicTacToe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameController gameController = new GameController();
            gameController.StartGame();
        }
        static void DisplayBoard(char[] symbolsPlaced)
        {
            Console.WriteLine(" {0} | {1} | {2} ", symbolsPlaced[0], symbolsPlaced[1], symbolsPlaced[2]);
            Console.WriteLine("-----------");
            Console.WriteLine(" {0} | {1} | {2} ", symbolsPlaced[3], symbolsPlaced[4], symbolsPlaced[5]);
            Console.WriteLine("-----------");
            Console.WriteLine(" {0} | {1} | {2} ", symbolsPlaced[6], symbolsPlaced[7], symbolsPlaced[8]);
        }

        static void ProceduralGame()
        {
                const int MIN_INPUT = 1;
                const int MAX_INPUT = 9;
                const int MAX_BOARDSIZE = 9;

                char[] symbolsPlaced = new char[MAX_BOARDSIZE] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
                int userInput = 0;
                int turnCount = 0;
                bool winCombination = false;
                bool isXTurn = true;
                bool validInput = false;


                while (!winCombination && turnCount < MAX_BOARDSIZE)
                {
                    DisplayBoard(symbolsPlaced);
                    Console.WriteLine("It's {0} turn.", isXTurn ? 'X' : 'O');
                    Console.WriteLine($"Input must be a number from {MIN_INPUT} to {MAX_INPUT}.");

                    while (!validInput)
                    {
                        try
                        {
                            userInput = int.Parse(Console.ReadLine());
                            if (userInput < MIN_INPUT || userInput > MAX_INPUT)
                            {
                                throw new Exception($"Input must be a number from {MIN_INPUT} to {MAX_INPUT}.");
                            }
                            if (symbolsPlaced[userInput - 1] != ' ')
                            {
                                throw new Exception("This cell is already occupied. Please choose another one.");
                            }
                            validInput = true;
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
                    validInput = false;

                    if (isXTurn)
                    {
                        symbolsPlaced[userInput - 1] = 'X';
                    }
                    else
                    {
                        symbolsPlaced[userInput - 1] = 'O';
                    }

                    Console.Clear();
                    // Check combinations

                    if ((symbolsPlaced[0] == symbolsPlaced[1] && symbolsPlaced[1] == symbolsPlaced[2] && symbolsPlaced[0] != ' ') ||
                        (symbolsPlaced[3] == symbolsPlaced[4] && symbolsPlaced[4] == symbolsPlaced[5] && symbolsPlaced[3] != ' ') ||
                        (symbolsPlaced[6] == symbolsPlaced[7] && symbolsPlaced[7] == symbolsPlaced[8] && symbolsPlaced[6] != ' ') ||
                        (symbolsPlaced[0] == symbolsPlaced[3] && symbolsPlaced[3] == symbolsPlaced[6] && symbolsPlaced[0] != ' ') ||
                        (symbolsPlaced[1] == symbolsPlaced[4] && symbolsPlaced[4] == symbolsPlaced[7] && symbolsPlaced[1] != ' ') ||
                        (symbolsPlaced[2] == symbolsPlaced[5] && symbolsPlaced[5] == symbolsPlaced[8] && symbolsPlaced[2] != ' ') ||
                        (symbolsPlaced[0] == symbolsPlaced[4] && symbolsPlaced[4] == symbolsPlaced[8] && symbolsPlaced[0] != ' ') ||
                        (symbolsPlaced[2] == symbolsPlaced[4] && symbolsPlaced[4] == symbolsPlaced[6] && symbolsPlaced[2] != ' '))
                    {
                        winCombination = true;
                        break;
                    }

                    turnCount++;

                    isXTurn = !isXTurn;
                }

                DisplayBoard(symbolsPlaced);
                if (!winCombination)
                {
                    Console.WriteLine("It's a draw!");
                }
                else
                {
                    Console.WriteLine("Player {0} wins!", isXTurn ? "X" : "O");
                }

            

        }
    }
}
