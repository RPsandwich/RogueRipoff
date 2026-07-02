using System;

namespace RogueRipoff
{
    class Program
    {
        static void Main(string[] args)

        {
            Random rng = new Random();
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
            // Scattered interior walls
            int numInteriorWalls = 12; // adjust to taste
            for (int i = 0; i < numInteriorWalls; i++)
            {
                int wallRow, wallCol;
                do
                {
                    wallRow = rng.Next(1, 9);   // avoid row 0 and row 9 (border)
                    wallCol = rng.Next(1, 19);  // avoid col 0 and col 19 (border)
                } while (map[wallRow, wallCol] != '.'); // only place on open floor

                map[wallRow, wallCol] = '#';
            }

            int playerRow = 5;
            int playerCol = 10;
            int playerScore = 0;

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

                    // Clear old interior walls (reset everything except border back to floor)
                    for (int row = 1; row < 9; row++)
                    {
                        for (int col = 1; col < 19; col++)
                        {
                            map[row, col] = '.';
                        }
                    }

                    // Generate new treasure position (avoid player)
                    do
                    {
                        treasureRow = rng.Next(0, 10);
                        treasureCol = rng.Next(0, 20);
                    } while ((treasureRow == playerRow && treasureCol == playerCol) || map[treasureRow, treasureCol] == '#');

                    map[treasureRow, treasureCol] = '$';

                    // Regenerate scattered interior walls (avoid player and treasure)

                    for (int i = 0; i < numInteriorWalls; i++)
                    {
                        int wallRow, wallCol;
                        do
                        {
                            wallRow = rng.Next(1, 9);
                            wallCol = rng.Next(1, 19);
                        } while (map[wallRow, wallCol] != '.'
                                || (wallRow == playerRow && wallCol == playerCol)
                                || (wallRow == treasureRow && wallCol == treasureCol));

                        map[wallRow, wallCol] = '#';
                    }
                }
            }
        }
    }
}