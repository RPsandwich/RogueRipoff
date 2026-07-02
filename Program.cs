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

            // SETUP - initial enemy placement
            int enemyRow, enemyCol;
            do
            {
                enemyRow = rng.Next(0, 10);
                enemyCol = rng.Next(0, 20);
            } while (map[enemyRow, enemyCol] == '#'
                     || (enemyRow == playerRow && enemyCol == playerCol)
                     || (enemyRow == treasureRow && enemyCol == treasureCol));

            bool isPlaying = true;

            while (isPlaying)
            {
                // Capture positions before any movement this turn (for swap detection)
                int oldPlayerRow = playerRow;
                int oldPlayerCol = playerCol;
                int oldEnemyRow = enemyRow;
                int oldEnemyCol = enemyCol;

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
                        else if (row == enemyRow && col == enemyCol)
                        {
                            Console.Write('E');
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

                // ENEMY MOVE (chase the player, avoiding walls, moves ~50% of turns)
                if (rng.Next(0, 5) == 0) // 50% chance to move this turn
                {
                    int newEnemyRow = enemyRow;
                    int newEnemyCol = enemyCol;

                    if (playerRow < enemyRow) newEnemyRow = enemyRow - 1;
                    else if (playerRow > enemyRow) newEnemyRow = enemyRow + 1;

                    if (playerCol < enemyCol) newEnemyCol = enemyCol - 1;
                    else if (playerCol > enemyCol) newEnemyCol = enemyCol + 1;

                    if (map[newEnemyRow, newEnemyCol] != '#')
                    {
                        enemyRow = newEnemyRow;
                        enemyCol = newEnemyCol;
                    }
                    else if (map[newEnemyRow, enemyCol] != '#')
                    {
                        enemyRow = newEnemyRow;
                    }
                    else if (map[enemyRow, newEnemyCol] != '#')
                    {
                        enemyCol = newEnemyCol;
                    }
                }

                // CHECK ENEMY COLLISION (including position swap)
                bool sameCell = (playerRow == enemyRow && playerCol == enemyCol);
                bool swapped = (playerRow == oldEnemyRow && playerCol == oldEnemyCol && enemyRow == oldPlayerRow && enemyCol == oldPlayerCol);

                if (sameCell || swapped)
                {
                    Console.Clear();
                    Console.WriteLine("The enemy caught you!");
                    Console.WriteLine($"Final Score: {playerScore}");
                    isPlaying = false;
                }

                // CHECK TREASURE COLLISION
                if (map[playerRow, playerCol] == '$')
                {
                    map[playerRow, playerCol] = '.';
                    playerScore++;

                    // Check win condition
                    if (playerScore == 10)
                    {
                        string winScreen = @"
                            _.--.
                        _.-'_:-'||
                    _.-'_.-::::'||
               _.-:'_.-::::::'  ||
             .'`-.-:::::::'     ||
            /.'`;|:::::::'      ||_
           ||   ||::::::'     _.;._'-._
           ||   ||:::::'  _.-!oo @.!-._'-.
           \'.  ||:::::.-!()oo @!()@.-'_.|
            '.'-;|:.-'.&$@.& ()$%-'o.'\U||
              `>'-.!@%()@'@_%-'_.-o _.|'||
               ||-._'-.@.-'_.-' _.-o  |'||
               ||=[ '-._.-\U/.-'    o |'||
               || '-.]=|| |'|      o  |'||
               ||      || |'|        _| ';
               ||      || |'|    _.-'_.-'
               |'-._   || |'|_.-'_.-'
            jgs '-._'-.|| |' `_.-'
                    '-.||_/.-'
    ";

                        Console.Clear();
                        Console.WriteLine("YOU WIN!");
                        Console.WriteLine(winScreen);
                        Console.WriteLine($"Final Score: {playerScore}");
                        isPlaying = false;
                    }
                    else
                    {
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
}