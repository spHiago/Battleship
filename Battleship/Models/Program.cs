using System;
using Battleship.Models;


namespace Battleship.Models
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Board myboard = new Board();
            myboard.PrintBoard();

            while (true)
            {
                myboard.PlaceCoordinate();
                myboard.PrintBoard();
            }
        }
    }
}