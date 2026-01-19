using System.Drawing;

namespace ConsoleApp1
{
    internal class Program
    {
        static Random rng = new Random();

        static Dictionary<int, Area> Tiles = new Dictionary<int, Area>
        {
            [1] = new Area(32, 22),
            [2] = new Area(37, 22),
            [3] = new Area(42, 22),
            [4] = new Area(32, 25),
            [5] = new Area(37, 25),
            [6] = new Area(42, 25),
            [7] = new Area(32, 28),
            [8] = new Area(37, 28),
            [9] = new Area(42, 28)
        };

        static GameState State = GameState.Playing;

        static List<string> emptyTable = new List<string>
        {
            "+----+----+----+",
            "|    |    |    |",
            "|    |    |    |",
            "+----+----+----+",
            "|    |    |    |",
            "|    |    |    |",
            "+----+----+----+",
            "|    |    |    |",
            "|    |    |    |",
            "+----+----+----+"
        };
        static void Main()
        {
            

             GameManager();
        }

        static void PrintTip()
        {
            List<string> numberedTable = new List<string>
            {
                "+----+----+----+",
                "| 1  | 2  | 3  |",
                "|    |    |    |",
                "+----+----+----+",
                "| 4  | 5  | 6  |",
                "|    |    |    |",
                "+----+----+----+",
                "| 7  | 8  | 9  |",
                "|    |    |    |",
                "+----+----+----+"
            };

            Console.WriteLine();
            Console.WriteLine("TIP: type numbers 1-9 to select your choice");

            for (int i = 0; i < numberedTable.Count; i++)
            {
                Console.WriteLine(numberedTable[i]);
            }

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine();
            }

            for (int i = 0; i < 50; i++)
            {
                Console.Write("_");
            }

            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine();
            }
        }


        static void PrintEmptyTable()
        {
            PrintTip();


            for (int i = 0; i < 24; i++)
            {
                Console.Write(" ");
            }
            Console.WriteLine("BOARD:");
            Console.WriteLine();

            for (int i = 0; i < emptyTable.Count; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine(emptyTable[i]);
            }
        }


        static void GameManager()
        {
            PrintBoard();

            while (State == GameState.Playing)
            {
                int choice = WaitForChoice();
                UpdateBoard(choice, true);
                PrintBoard();
                CheckCondition();


                int botChoice = GetBotChoice();
                UpdateBoard(botChoice, false);
                PrintBoard();
                CheckCondition();   
            }
        }

        


        static int WaitForChoice()
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write("Enter your choice (1-9): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 9)
                {
                    Console.WriteLine($"You selected: {choice}");
                    if (Tiles[choice].State != TileState.Empty)
                    {
                        Console.WriteLine("Tile already occupied. Please choose another tile.");
                        PrintBoard();
                    }
                    else
                    {
                        return choice;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 9.");
                    PrintBoard();
                }
            }
        }


        static void PrintBoard()
        {
            Console.Clear();
            PrintEmptyTable();
            for (int i = 1; i <= 9; i++)
            {
                if (Tiles[i].State == TileState.Player)
                {
                    Console.SetCursorPosition(Tiles[i].X, Tiles[i].Y);
                    Console.Write("X");
                }
                else if (Tiles[i].State == TileState.Bot)
                {
                    Console.SetCursorPosition(Tiles[i].X, Tiles[i].Y);
                    Console.Write("O");
                }
            }
        }
        static void UpdateBoard(int choice, bool player = true)
        {
            Console.SetCursorPosition(Tiles[choice].X, Tiles[choice].Y);
            if (player)
            {
                Tiles[choice].State = TileState.Player;
            }
            else
            {
                Tiles[choice].State = TileState.Bot;
            }
        }

        static int GetBotChoice()
        {
            int botChoice;
            do
            {
                botChoice = rng.Next(1, 9 + 1);
            }
            while (Tiles[botChoice].State != TileState.Empty);

            return botChoice;
        }

        static void CheckCondition()
        {
            if (CheckWin(TileState.Player))
            {
                Console.Clear();
                Console.WriteLine("PLAYER WINSSSSSSS!!!!!");
                Environment.Exit(0);
                return;
            }

            if (CheckWin(TileState.Bot))
            {
                Console.Clear();
                Console.WriteLine("BOT WINSSSSSSS!!!!!");
                Environment.Exit(0);
                return;
            }

            bool draw = true;
            for (int i = 1; i <= 9; i++)
            {
                if (Tiles[i].State == TileState.Empty)
                {
                    draw = false;
                    break;
                }
            }

            if (draw)
            {
                Console.Clear();
                Console.WriteLine("NOBODY WINSSSSS D;");
                Environment.Exit(0);
            }
        }

        static bool CheckWin(TileState state)
        {
            return
                (Tiles[1].State == state && Tiles[2].State == state && Tiles[3].State == state) ||
                (Tiles[4].State == state && Tiles[5].State == state && Tiles[6].State == state) ||
                (Tiles[7].State == state && Tiles[8].State == state && Tiles[9].State == state) ||
                //////////////////////////////////////////////////////////////////////////////////
                (Tiles[1].State == state && Tiles[4].State == state && Tiles[7].State == state) ||
                (Tiles[2].State == state && Tiles[5].State == state && Tiles[8].State == state) ||
                (Tiles[3].State == state && Tiles[6].State == state && Tiles[9].State == state) ||
                //////////////////////////////////////////////////////////////////////////////////
                (Tiles[1].State == state && Tiles[5].State == state && Tiles[9].State == state) ||
                (Tiles[3].State == state && Tiles[5].State == state && Tiles[7].State == state);
        }

    }
}