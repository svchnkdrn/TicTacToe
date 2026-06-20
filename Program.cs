using System.Formats.Asn1;
using System.Globalization;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] field =
            {
                {"1","2","3"},
                {"4","5","6"},
                {"7","8","9"}
            };
            int lengthOfGameField = field.GetLength(0) * 3;
            string spielerEinSign = "☓";
            string spielerZweiSign = "○";
            string activeSpielerSign = "";
            bool finish = false;
            int count = 0;

            string title = "Tic Tac Toe Game: ";
            Console.ForegroundColor = ConsoleColor.Magenta;
            System.Console.WriteLine(new string('=', 32));
            System.Console.WriteLine(title.PadLeft((32 + title.Length) / 2));
            System.Console.WriteLine(new string('=', 32));
            Console.ResetColor();

            System.Console.WriteLine("for single-player-game enter 1, for two-players-game enter 2");
            int gametype = Convert.ToInt32(Console.ReadLine());
            if (gametype == 1)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                System.Console.WriteLine("You play against the computer. Make a move: ");
                Console.ResetColor();
                printField(field);
                while (!finish)
                {
                    var chosenField = Validation();
                    activeSpielerSign = spielerEinSign.ToString();
                    fieldAfterMove(chosenField, field, activeSpielerSign);

                    printField(field);
                    count += 1;

                    if (whoWins(field, spielerEinSign))
                    {

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine($"Player one won!");
                        Console.ResetColor();
                        finish = true;
                    }
                    else if (count == 9)
                    {
                        System.Console.WriteLine("Draw!");
                        finish = true;
                    }
                    else
                    {
                        activeSpielerSign = spielerZweiSign.ToString();
                        int move = ComputerMove(field);
                        fieldAfterMove(move, field, activeSpielerSign);
                        count += 1;
                        printField(field);

                        if (whoWins(field, spielerZweiSign))
                        {
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine($"You've lost!");
                            Console.ResetColor();

                            finish = true;
                        }
                    }
                }
            }
            else
            {
                printField(field);

                while (!finish)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Spieler Eins. Choose the field: ");
                    Console.ResetColor();
                    var chosenField = Validation();

                    activeSpielerSign = spielerEinSign.ToString();
                    fieldAfterMove(chosenField, field, activeSpielerSign);

                    printField(field);
                    count += 1;

                    if (whoWins(field, spielerEinSign))
                    {

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine($"Player one won!");
                        Console.ResetColor();
                        finish = true;
                    }
                    else if (count == 9)
                    {
                        System.Console.WriteLine("Draw!");
                        finish = true;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Spieler Zwei. Choose the field: ");
                        Console.ResetColor();
                        chosenField = Validation();

                        activeSpielerSign = spielerZweiSign.ToString();
                        fieldAfterMove(chosenField, field, activeSpielerSign);
                        count += 1;
                        printField(field);

                        if (whoWins(field, spielerZweiSign))
                        {
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine($"Player two won!");
                            Console.ResetColor();
                            finish = true;
                        }
                    }
                }




            }
        }

        static string[,] fieldAfterMove(int chosenField, string[,] field, string activeSpielerSign)
        {
            //ckecks if field taken, if not change field sign to the activePlayerSign
            switch (chosenField)
            {
                case 1:
                    checkIfTaken(field, 0, 0, activeSpielerSign);
                    break;
                case 2:
                    checkIfTaken(field, 0, 1, activeSpielerSign);
                    break;
                case 3:
                    checkIfTaken(field, 0, 2, activeSpielerSign);
                    break;
                case 4:
                    checkIfTaken(field, 1, 0, activeSpielerSign);
                    break;
                case 5:
                    checkIfTaken(field, 1, 1, activeSpielerSign);
                    break;
                case 6:
                    checkIfTaken(field, 1, 2, activeSpielerSign);
                    break;
                case 7:
                    checkIfTaken(field, 2, 0, activeSpielerSign);
                    break;
                case 8:
                    checkIfTaken(field, 2, 1, activeSpielerSign);
                    break;
                case 9:
                    checkIfTaken(field, 2, 2, activeSpielerSign);
                    break;
            }
            return field;
        }

        static int Validation()
        {
            string chosenField = Console.ReadLine();
            int chosenFieldNumber = 0;
            while (string.IsNullOrEmpty(chosenField) || !int.TryParse(chosenField, out chosenFieldNumber) || !(chosenFieldNumber >= 1 && chosenFieldNumber <= 9))
            {
                Console.WriteLine("Wrong format. Try again: ");
                chosenField = Console.ReadLine();
            }
            return chosenFieldNumber;
        }
        static string[,] printField(string[,] field)
        {
            //prints the field
            string topLine = "┌─────┬─────┬─────┐";
            System.Console.WriteLine(topLine.PadLeft((32 + topLine.Length) / 2));
            for (int r = 0; r < field.GetLength(0); r++)
            {
                System.Console.Write("".PadLeft(6));
                for (int c = 0; c < field.GetLength(1); c++)
                {
                    if (field[r, c] == "☓")
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                    }
                    else if (field[r, c] == "○")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }
                    else
                    {
                        Console.ResetColor();
                    }
                    Console.Write($"   {field[r, c]}  ");
                    Console.ResetColor();
                }
                Console.WriteLine();
                if (r != field.GetLength(0) - 1)
                {
                    string midLine = "├─────┼─────┼─────┤";
                    System.Console.WriteLine(midLine.PadLeft((32 + midLine.Length) / 2));
                }
            }
            string bottomLine = "└─────┴─────┴─────┘";
            System.Console.WriteLine(bottomLine.PadLeft((32 + bottomLine.Length) / 2));

            return field;
        }
        static string[,] checkIfTaken(string[,] field, int row, int col, string activeSpielerSign)
        {
            //checks if field is taken
            bool isTakenByPlayerOne = field[row, col] == "☓";
            bool isTakenByPlayerTwo = field[row, col] == "○";
            if (isTakenByPlayerOne)
            {
                Console.WriteLine("This Field is already taken by player one!");
                int newField = Validation();
                fieldAfterMove(newField, field, activeSpielerSign);
            }
            if (isTakenByPlayerTwo)
            {
                Console.WriteLine("This Field is already taken by player two!");
                int newField = Validation();
                fieldAfterMove(newField, field, activeSpielerSign);
            }
            else
            {
                field[row, col] = activeSpielerSign;

            }
            return field;
        }
        static bool whoWins(string[,] field, string playerSign)
        {
            //column
            for (int row = 0; row < field.GetLength(0); row++)
            {
                if (field[row, 0] == playerSign && field[row, 1] == playerSign && field[row, 2] == playerSign)
                {
                    return true;
                }
            }
            //row
            for (int col = 0; col < field.GetLength(1); col++)
            {
                if (field[0, col] == playerSign && field[1, col] == playerSign && field[2, col] == playerSign)
                {
                    return true;
                }
            }
            //diagonal
            if (field[0, 0] == playerSign && field[1, 1] == playerSign && field[2, 2] == playerSign)
            {
                return true;
            }

            if (field[0, 2] == playerSign && field[1, 1] == playerSign && field[2, 0] == playerSign)
            {
                return true;
            }

            return false;

        }
        static int WayToWinOrProtect(string[,] field, string playerSign, string gegnerPlayer)
        {


            int[,] winningLines =
                {
                    {1,2,3},
                    {4,5,6},
                    {7,8,9},
                    {1,4,7},
                    {2,5,8},
                    {3,6,9},
                    {1,5,9},
                    {3,5,7}
                };
            for (int i = 0; i < winningLines.GetLength(0); i++)
            {
                int emptyCell = 0;
                int count = 0;
                for (int j = 0; j < winningLines.GetLength(1); j++)
                {
                    int cell = winningLines[i, j];

                    int row = (cell - 1) / field.GetLength(0);
                    int col = (cell - 1) % field.GetLength(1);

                    bool isTakenByYou = field[row, col] == playerSign;
                    if (isTakenByYou)
                    {
                        count++;
                    }
                    bool isTakenByGegner = field[row, col] == gegnerPlayer;
                    if (!isTakenByYou && !isTakenByGegner)
                    {
                        emptyCell = cell;
                    }

                }
                if (count == 2 && emptyCell != 0)
                {
                    return emptyCell;

                }
            }
            return 0;
        }
        static int ComputerMove(string[,] field)
        {
            int move = 0;
            int emptyCell = WayToWinOrProtect(field, "○", "☓");
            if (emptyCell != 0)
            {
                move = emptyCell;
                return move;
            }
            else
            {
                emptyCell = WayToWinOrProtect(field, "☓", "○");
                if (emptyCell != 0)
                {
                    move = emptyCell;
                    return move;
                }
                else if (!(field[1, 1] == "☓") && !(field[1, 1] == "○"))
                {
                    move = 5;
                    return move;
                }

                int[] corners = { 1, 3, 7, 9 };
                for (int j = 0; j < corners.Length; j++)
                {
                    int cell = corners[j];
                    int row = (cell - 1) / field.GetLength(0);
                    int col = (cell - 1) % field.GetLength(1);
                    bool isTaken = field[row, col] == "☓" || field[row, col] == "○";
                    if (!isTaken)
                    {
                        move = cell;
                        return move;
                    }
                }
                int[] rest = { 2, 4, 6, 8 };
                for (int j = 0; j < rest.Length; j++)
                {
                    int cell = rest[j];
                    int row = (cell - 1) / field.GetLength(0);
                    int col = (cell - 1) % field.GetLength(1);
                    bool isTaken = field[row, col] == "☓" || field[row, col] == "○";
                    if (!isTaken)
                    {
                        move = cell;
                        return move;
                    }
                }
            }

            return move;
        }

    }
}



