using System;
using System.Threading;
using System.Collections.Generic;

namespace ConsoleGame
{
    class Program
    {
        // 1. CREATE A DIRECTION ENUM
        // This is a custom data type that only allows these four specific values
        enum Direction { Up, Down, Left, Right }

        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            int width = 40;
            int height = 20;

            List<int> bodyX = new List<int>();
            List<int> bodyY = new List<int>();

            bodyX.Add(width / 2);
            bodyY.Add(height / 2);

            int score = 0;
            bool isRunning = true;

            // 2. SET THE STARTING DIRECTION
            // The snake will automatically start moving Right as soon as the game begins
            Direction currentDir = Direction.Right;

            Random rand = new Random();
            int berryX = rand.Next(1, width - 1);
            int berryY = rand.Next(1, height - 1);

            Console.Clear();

            // DRAW GARDEN AND BORDERS
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Console.SetCursorPosition(x, y);
                    if (y == 0 || y == height - 1 || x == 0 || x == width - 1)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("█");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.Write(".");
                    }
                }
            }

            Console.SetCursorPosition(berryX, berryY);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("@");

            // THE GAME LOOP
            while (isRunning)
            {
                int currentHeadX = bodyX[0];
                int currentHeadY = bodyY[0];

                int nextX = currentHeadX;
                int nextY = currentHeadY;

                // --- A. INPUT (UPDATE DIRECTION) ---
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                    // We add an extra check to prevent 180-degree turns
                    // For example, if currentDir is Right, we ignore the Left arrow
                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            if (currentDir != Direction.Down) currentDir = Direction.Up;
                            break;
                        case ConsoleKey.DownArrow:
                            if (currentDir != Direction.Up) currentDir = Direction.Down;
                            break;
                        case ConsoleKey.LeftArrow:
                            if (currentDir != Direction.Right) currentDir = Direction.Left;
                            break;
                        case ConsoleKey.RightArrow:
                            if (currentDir != Direction.Left) currentDir = Direction.Right;
                            break;
                        case ConsoleKey.Escape:
                            isRunning = false;
                            break;
                    }
                }

                // --- B. CALCULATE NEXT POSITION ---
                // Based on whatever currentDir is set to, we calculate the next step
                switch (currentDir)
                {
                    case Direction.Up: nextY--; break;
                    case Direction.Down: nextY++; break;
                    case Direction.Left: nextX--; break;
                    case Direction.Right: nextX++; break;
                }

                // --- C. COLLISION DETECTION ---
                // Border Collision
                if (nextX <= 0) nextX = 1;
                if (nextX >= width - 1) nextX = width - 2;
                if (nextY <= 0) nextY = 1;
                if (nextY >= height - 1) nextY = height - 2;

                // Self Collision
                for (int i = 0; i < bodyX.Count; i++)
                {
                    if (nextX == bodyX[i] && nextY == bodyY[i])
                    {
                        isRunning = false;
                    }
                }

                // Berry Collision
                bool ateBerry = false;
                if (nextX == berryX && nextY == berryY)
                {
                    ateBerry = true;
                    score++;

                    berryX = rand.Next(1, width - 1);
                    berryY = rand.Next(1, height - 1);

                    Console.SetCursorPosition(berryX, berryY);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("@");
                }

                // --- D. UPDATE SNAKE BODY ---
                bodyX.Insert(0, nextX);
                bodyY.Insert(0, nextY);

                if (!ateBerry)
                {
                    int tailIndex = bodyX.Count - 1;

                    Console.SetCursorPosition(bodyX[tailIndex], bodyY[tailIndex]);
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(".");

                    bodyX.RemoveAt(tailIndex);
                    bodyY.RemoveAt(tailIndex);
                }

                // --- E. RENDER THE SNAKE ---
                Console.SetCursorPosition(bodyX[0], bodyY[0]);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("█");

                if (bodyX.Count > 1)
                {
                    Console.SetCursorPosition(bodyX[1], bodyY[1]);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("▓");
                }

                // --- F. SCOREBOARD ---
                Console.SetCursorPosition(0, height + 1);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"Length: {bodyX.Count} | Berries: {score}  ");

                // Note: I increased the sleep time to 100ms. Since the snake never stops 
                // moving now, 50ms is usually way too fast for a beginner to control!
                Thread.Sleep(100);
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"GAME OVER! Final Length: {bodyX.Count}");
        }
    }
}