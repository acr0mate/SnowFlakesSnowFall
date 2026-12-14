using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SnowFall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;
            Random random = new Random();

            int count = 65;
            double[] x = new double[count];
            double[] y = new double[count];
            double[] speed = new double[count];
            double[] swayOffset = new double[count];
            char[] symbols = new char[count];
            ConsoleColor[] colors = new ConsoleColor[count];

            char[] smallFlakes = { '.', '·' };
            char[] largeFlakes = { '*', '+' };

            for (int i = 0; i < count; i++)
            {
                x[i] = random.Next(width);
                y[i] = random.Next(height);
                swayOffset[i] = random.NextDouble() * Math.PI * 2;
                SetupFlake(i, random, smallFlakes, largeFlakes, symbols, colors, speed);
            }

            
            char[,] screenChars = new char[height, width];
            ConsoleColor[,] screenColors = new ConsoleColor[height, width];
            double time = 0;

            while (true)
            {
                
                for (int row = 0; row < height; row++)
                {
                    for (int col = 0; col < width; col++)
                    {
                        screenChars[row, col] = ' ';
                        screenColors[row, col] = ConsoleColor.Black;
                    }
                }

                
                for (int i = 0; i < count; i++)
                {
                    double currentX = x[i] + Math.Sin(time + swayOffset[i]) * 1.5;
                    int drawX = ((int)Math.Round(currentX) + width) % width;
                    int drawY = (int)y[i];

                    if (drawY >= 0 && drawY < height)
                    {
                        
                        if (screenChars[drawY, drawX] == ' ' || colors[i] == ConsoleColor.White)
                        {
                            screenChars[drawY, drawX] = symbols[i];
                            screenColors[drawY, drawX] = colors[i];
                        }
                    }

                    y[i] += speed[i];

                    
                    if (y[i] >= height)
                    {
                        y[i] = 0;
                        x[i] = random.Next(width);
                        SetupFlake(i, random, smallFlakes, largeFlakes, symbols, colors, speed);
                    }
                }

                
                Console.SetCursorPosition(0, 0);
                ConsoleColor currentColor = ConsoleColor.White;
                Console.ForegroundColor = currentColor;
                StringBuilder line = new StringBuilder(width);

                for (int row = 0; row < height - 1; row++)
                {
                    line.Clear();
                    for (int col = 0; col < width; col++)
                    {
                        char ch = screenChars[row, col];
                        ConsoleColor colColor = screenColors[row, col];

                        
                        if (ch != ' ' && colColor != currentColor)
                        {
                            Console.Write(line.ToString());
                            line.Clear();
                            currentColor = colColor;
                            Console.ForegroundColor = currentColor;
                        }
                        line.Append(ch);
                    }
                    Console.WriteLine(line.ToString());
                }

                time += 0.1;
                Thread.Sleep(65);
            }
        }

        static void SetupFlake(int i, Random random, char[] small, char[] large, char[] symbols, ConsoleColor[] colors, double[] speed)
        {
            if (random.Next(2) == 0)
            {
                symbols[i] = small[random.Next(small.Length)];
                colors[i] = ConsoleColor.DarkGray;
                speed[i] = 0.25 + random.NextDouble() * 0.2;
            }
            else
            {
                symbols[i] = large[random.Next(large.Length)];
                colors[i] = random.Next(2) == 0 ? ConsoleColor.White : ConsoleColor.Gray;
                speed[i] = 0.55 + random.NextDouble() * 0.25;
            }
        }
    }
}