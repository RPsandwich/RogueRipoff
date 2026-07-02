using System;

namespace RogueRipoff
{
    class Program
    {
        static void Main(string[] args)
        
        {
            string titleScreen = @"
                _____                          _____  _              __  __ 
                |  __ \                        |  __ \(_)            / _|/ _|
                | |__) |___   __ _ _   _  ___  | |__) |_ _ __   ___ | |_| |_ 
                |  _  // _ \ / _` | | | |/ _ \ |  _  /| | '_ \ / _ \|  _|  _|
                | | \ \ (_) | (_| | |_| |  __/ | | \ \| | |_) | (_) | | | |  
                |_|  \_\___/ \__, |\__,_|\___| |_|  \_\_| .__/ \___/|_| |_|  
                            __/ |                     | |                  
                            |___/                      |_|                  
                ";

                Console.WriteLine(titleScreen);
                Console.WriteLine("PRESS ENTER TO START");

                ConsoleKeyInfo startkeyInfo;
                do
                {
                    startkeyInfo = Console.ReadKey();
                } while (startkeyInfo.Key != ConsoleKey.Enter);

                Console.Clear();


            // SETUP (runs once)
            char[,] map = new char[10, 20];

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 20; col++)
                {
                    map[row, col] = '.';
                }
            }
            // Add border walls
            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 20; col++)
                {
                    if (row == 0 || row == 9 || col == 0 || col == 19)
                    {
                        map[row, col] = '#';
                    }
                }
            }
            
            int playerRow = 5;
            int playerCol = 10;
            int playerScore = 0;

            Random rng = new Random();
            
            // SETUP - initial treasure placement
            int treasureRow, treasureCol;
            do
            {
                treasureRow = rng.Next(0, 10);
                treasureCol = rng.Next(0, 20);
            } while (map[treasureRow, treasureCol] == '#');

            map[treasureRow, treasureCol] = '$';


            bool isPlaying = true;

            while (isPlaying)
            {
                // DRAW (runs every loop)
                Console.Clear();
                Console.WriteLine($"Score: {playerScore}");
                for (int row = 0; row < 10; row++)
                {
                    for (int col = 0; col < 20; col++)
                    {
                        if (row == playerRow && col == playerCol)
                        {
                            Console.Write('@');
                        }
                        else
                        {
                            Console.Write(map[row, col]);
                        }
                    }
                    Console.WriteLine();
                }

                // INPUT
                ConsoleKeyInfo keyInfo = Console.ReadKey();

                // MOVE
                if (keyInfo.Key == ConsoleKey.W)
                {
                    if (playerRow > 0 && map[playerRow - 1, playerCol] != '#')
                    {
                        playerRow = playerRow - 1;
                    }
                }
                else if (keyInfo.Key == ConsoleKey.S)
                {
                    if (playerRow < 9 && map[playerRow + 1, playerCol] != '#')
                    {
                        playerRow = playerRow + 1;
                    }
                }
                else if (keyInfo.Key == ConsoleKey.A)
                {
                    if (playerCol > 0 && map[playerRow, playerCol - 1] != '#')
                    {
                        playerCol = playerCol - 1;
                    }
                }
                else if (keyInfo.Key == ConsoleKey.D)
                {
                    if (playerCol < 19 && map[playerRow, playerCol + 1] != '#')
                    {
                        playerCol = playerCol + 1;
                    }
                }

                if (map[playerRow, playerCol] == '$')
                {
                    map[playerRow, playerCol] = '.';
                    playerScore++;

                // Generate new treasure position
                do
                {
                    treasureRow = rng.Next(0, 10);
                    treasureCol = rng.Next(0, 20);
                } 
                while ((treasureRow == playerRow && treasureCol == playerCol) || map[treasureRow, treasureCol] == '#');

                map[treasureRow, treasureCol] = '$';
                }
            }        
        }
    }
}