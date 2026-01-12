using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battleship.Models
{
    public class Board
    {
        public char[,] board;

        public Board()
        {
            board = new char[10, 10];

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    board[i, j] = '.';
                }
            }
        }

        public void PrintBoard()
        {
            Console.Write("  " + 'A');
            for (char cab = 'B'; cab <= 'J'; cab++)
            {
                Console.Write(" " + cab);
            }
            Console.WriteLine();
            for (int i = 0; i < 10; i++)
            {
                Console.Write(i + 1 + " ");
                for (int j = 0; j < 10; j++)
                    Console.Write(board[i, j] + " ");

                Console.WriteLine();
            }
        }

        public void PlaceCoordinate()
        {
            bool valid = false;

            while (!valid)
            {
                Console.WriteLine("Digite as coordenadas (ex: A1).");
                string InputWithSpace = Console.ReadLine();
                string InputWithMinusculo = InputWithSpace.Replace(" ", "");
                string input = InputWithMinusculo.ToUpper();
                int col = input[0];
                int row = int.Parse(input.Substring(1));
                col = col - 'A';
                row = row - 1;

                if (row >= 0 && row < 10 && col >= 0 && col < 10)
                {
                    board[row, col] = 'X';
                    valid = true;
                }
                else
                    Console.WriteLine("Coordenada inválida, tente novamente.");
            }
        }
    }
}
