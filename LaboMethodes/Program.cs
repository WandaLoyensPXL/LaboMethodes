using System.Data;
using System.Runtime.InteropServices;

namespace LaboMethodes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShowTitle();
            ShowIntro();
            StartGame();

        }
        static void ShowTitle()
        {
            Console.Clear();
            Console.WriteLine(@"
 ___     ___                  ___
| __|___/  _| ___  __   ___  | _ \___  ___ _ __
| _|(_-<| |_ /^_^\|'_ \/ -_) |   / _ \/ _ \ '  \
|___/__/\___|\___/|.__/\___| |_|_\___/\___/_|_|_|
                  |_|
================================================
");
        }
        static void ShowIntro()
        {
            Console.WriteLine("Solve the puzzles before time runs out!");
            Console.WriteLine("Press enter to start your adventure...");
            Console.ReadLine();
        }
        static void ShowColoredText(string text, ConsoleColor color, bool appendLine = false)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            if (appendLine)
            {
                Console.WriteLine();
            }
            Console.ResetColor();
        }
        static void ShowStatus(int timeLeft, bool keypadSolved, bool riddleSolved, bool Blender, bool Maze)
        {
            ShowColoredText($"Lives left: {timeLeft} lives", ConsoleColor.Blue, true);
            ShowColoredText($"Keypad: {(keypadSolved ? "solved" : "unsolved")}", ConsoleColor.Blue, true);
            ShowColoredText($"Riddle: {(riddleSolved ? "solved" : "unsolved")}", ConsoleColor.Blue, true);
            ShowColoredText($"Blender: {(Blender ? "solved" : "unsolved")}", ConsoleColor.Blue, true);
            ShowColoredText($"Maze: {(Maze ? "solved" : "unsolved")}", ConsoleColor.Blue, true);
            Console.WriteLine();
        }
        static void Guide() {
            ShowColoredText("Solve all the puzzles to open the final door and finish the game.", ConsoleColor.Blue, true);
            ShowColoredText("Run out of lives, you lose.", ConsoleColor.Blue, true);
            ShowColoredText("Escape before that, you win", ConsoleColor.Blue, true);
            ShowColoredText("Make sure you find all the necesarry puzzle pieces before you attempt to make guesses.", ConsoleColor.Green, true);
            ShowColoredText("1: Solve the keypad, find the 3-digit code.", ConsoleColor.Magenta, true);
            ShowColoredText("2: Solve the riddle, figure out the word needed for this riddle.", ConsoleColor.Magenta, true);
            ShowColoredText("3: Fix the gears, start with the waterwheel house, and use it to power the blender correctly. Use all gears for the correct answer.", ConsoleColor.Magenta, true);
            ShowColoredText("4: Find the exit to the maze, be sure to have the map on hand.", ConsoleColor.Magenta, true);
            ShowColoredText("7: this is just a slots machine. Gamble away your lives in a chance to gain more or lose it all.", ConsoleColor.Magenta, true);
            ShowColoredText("9: attempt a guess at the final door's code. Only possible after solving the other 4 puzzles.", ConsoleColor.Magenta, true);
            Console.ReadKey();
        }
        static void ShowMenu()
        {
            ShowColoredText("Choose an action:", ConsoleColor.White, true);
            ShowColoredText("  0) Show guide", ConsoleColor.White, true);
            ShowColoredText("  1) Try keypad", ConsoleColor.White, true);
            ShowColoredText("  2) Solve riddle", ConsoleColor.White, true);
            ShowColoredText("  3) Fix mechanism", ConsoleColor.White, true);
            ShowColoredText("  4) Escape maze", ConsoleColor.White, true);
            ShowColoredText("  7) Hit the slots", ConsoleColor.White, true);
            ShowColoredText("  9) Open final door", ConsoleColor.White, true);
            ShowColoredText("Your choice: ", ConsoleColor.White, false);
        }
        static int ReadAction()
        {
            string input = Console.ReadLine();
            if (int.TryParse(input, out int choice))
            {
                return choice;
            }
            return -1;
        }
        static int ApplyPenalty(int timeLeft, int penalty)
        {
            int newTime = timeLeft - penalty;
            if (newTime < 0)
            {
                newTime = 0;
            }
            if (penalty < 0) { ShowColoredText($"lives gained: {Math.Abs(penalty)} lives.", ConsoleColor.DarkYellow, true); }
            else { ShowColoredText($"Lives penalty: -{penalty} live(s).", ConsoleColor.DarkYellow, true); }
            return newTime;
        }
        static bool TryKeypad()
        {
            ShowColoredText("Enter 3-digit keypad code: ", ConsoleColor.Magenta);
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int Keynotes))
            {
                ShowColoredText("Invalid code (not a number)", ConsoleColor.DarkRed, true);
                return false;
            }
            if (Keynotes != 314)
            {
                ShowColoredText("Wrong code.", ConsoleColor.Red, true);
                return false;
            }
            ShowColoredText("Keypad unlocked!", ConsoleColor.Green, true);
            return true;
        }
        static bool SolveRiddle()
        {
            ShowColoredText("Riddle: Speak friend and enter...", ConsoleColor.Magenta, true);
            ShowColoredText("Type the secret word: ", ConsoleColor.Magenta);

            string answer = Console.ReadLine();
           //zet alle spaties naar geen spatie
           // answer.ToLower(); //zet het antwoord naar kleine letters
            if (string.Equals(answer.Trim().ToLower(), "open-sesame"))
            {
                ShowColoredText("The wall slides aside.", ConsoleColor.Green, true);
                return true;
            }
            ShowColoredText("The wall remains silent.", ConsoleColor.Red, true);
            return false;
        }
        static int gamblingSlotsNumbers() 
        { 
            Random SingleSlot = new Random();
            return SingleSlot.Next(1,10);
        }
        static void gamblingSlotsWritten(int SingleSlot)
        {
            switch (SingleSlot)
            {
                    case 1:
                    ShowColoredText(@"
    _
 __/ | 
|__  |
   | | 
   | |
   | |
 __| |__ 
|_______|
", ConsoleColor.DarkYellow);
                    break;
                    case 2:
                    ShowColoredText(@"
  _____
 / / \ \ 
| |  / / 
--- / /
   / /
  / /
 / /____
|_______|
", ConsoleColor.DarkYellow);
                    break;
                    case 3:
                    ShowColoredText(@"
 ______
|_____ \
      | |
  ___/ /
 |___  \
     \  |
 ____/  |
|______/
", ConsoleColor.DarkYellow);
                    break;
                    case 4:
                    ShowColoredText(@"   
  / /| |
 / / | |
/ /__| | 
|____| |
     | |
     | |
     | |
    |___|
", ConsoleColor.DarkYellow);
                    break;
                    case 5:
                    ShowColoredText(@"
________
|  _____|
| |____
|_____ \
      \ \
 _    | |  
| |___/ |
 \_____/
", ConsoleColor.DarkYellow);
                    break;
                    case 6:
                    ShowColoredText(@"
  _____
 /   __|  
|  /   
|  \___
|   _  \
|  / \  |
|  \_/  |
 \_____/
", ConsoleColor.DarkRed);
                    break;
                    case 7:
                    ShowColoredText(@"
 _______
| ____  |
|_|  / /
    / /
   / / 
  / /
 / /  
/_/
", ConsoleColor.Yellow);
                    break;
                    case 8:
                    ShowColoredText(@"
  _____
 /  _  \
|  |_|  |
 \     /
 /  _  \
|  | |  |
|  |_|  |
 \_____/
", ConsoleColor.DarkYellow);
                    break;
                    case 9:
                    ShowColoredText(@"
  _____
 /  _  \
|  |_|  |
 \___   |
     |  |
 _   |  |
| |__|  |
 \_____/
", ConsoleColor.DarkYellow);
                    break;
            }
        }
        static int gamblingSlotsShow()
        {
           int slot1 = gamblingSlotsNumbers();
           int slot2 = gamblingSlotsNumbers();
           int slot3 = gamblingSlotsNumbers();
            gamblingSlotsWritten(slot1); gamblingSlotsWritten(slot2); gamblingSlotsWritten(slot3);

            if (slot1 == slot2 && slot1 == slot3 && slot1 == 7) { ShowColoredText("JACKPOT!!!", ConsoleColor.Yellow, true); return 777; }         
            if (slot1 == slot2 && slot1 == slot3 && slot1 == 6) { ShowColoredText("BIG LOSS!!!", ConsoleColor.DarkRed, true); return 666; }
            if (slot1 == slot2 && slot1 == slot3) { ShowColoredText("WINNER!!!", ConsoleColor.Green, true); return 999; }
            ShowColoredText("YOU LOSE!!!", ConsoleColor.Red, true); return 000;
        } 
        static bool GearsCode()
        {
            ShowColoredText("Insert the directions the cogs turn in from start to end (R/L): ", ConsoleColor.Magenta, true);
            string GearsOrder = Console.ReadLine();
            if (!string.Equals(GearsOrder.Trim().ToUpper(), "LRLRRLRRLRRLLRLR")) {
                ShowColoredText("The gears malfunction.", ConsoleColor.Red, true);
                return false;
            }
            ShowColoredText("The gears turn smoothly.", ConsoleColor.Green, true);
            return true;
        }
        static bool MazeExit()
        {
            ShowColoredText("What exit is the correct one? ", ConsoleColor.Magenta);
            if (!int.TryParse(Console.ReadLine(), out int maze))
            {
                ShowColoredText("not a number (dumbass).", ConsoleColor.White, true);
                return false;
            }
            if (maze != 5) { ShowColoredText("You are still in the maze...", ConsoleColor.Red, true); return false; }
            ShowColoredText("You escaped the maze!", ConsoleColor.Green, true); return true; 
        }
        static bool Finaldoor(bool keypadSolved, bool riddleSolved, bool GearsCodeSolved, bool MazeExit)
        {
            if (!keypadSolved || !riddleSolved || !GearsCodeSolved || !MazeExit)
            {
                ShowColoredText("The final door won’t budge. Solve the other puzzles first.", ConsoleColor.Red, true);
                return false;
            }
            ShowColoredText("Final number (1..5): ", ConsoleColor.Magenta);
            string input = Console.ReadLine();
            int.TryParse(input, out int doorCode);
            if (doorCode >= 6 || doorCode < 1)
            {
             ShowColoredText("That is not between 1 and 5.", ConsoleColor.DarkRed, true);
             return false;
            }
            if (doorCode != 3) { ShowColoredText("A buzzer sounds. Wrong!", ConsoleColor.Red, true); return false; }
            ShowColoredText("You hear the lock click!", ConsoleColor.Green, true); return true;
        }
        static void StartGame()
        {
            bool escaped = false;
            int timeLeft = 60;
            bool keypadSolved = false;
            bool riddleSolved = false;
            bool GearsCodeSolved = false;
            bool Mazeexit = false;
            int resultsSlots;
            do
            {
                ShowTitle();
                ShowStatus(timeLeft, keypadSolved, riddleSolved, GearsCodeSolved, Mazeexit);
                ShowMenu();
                int choice = ReadAction();

                switch (choice)
                {
                    case 0:
                        Guide();
                        break;

                    case 1:
                        if (keypadSolved == true){ break;}
                        keypadSolved = TryKeypad();
                        if (keypadSolved == false) { timeLeft = ApplyPenalty(timeLeft, 2); }
                        else { keypadSolved = true; }
                        Console.ReadKey();
                        break;
                    //andere optie
                    //if (!keypadSolved)
                    //{ keypadSolved =TryKeypad(); }
                    //if (!keypadSolved)
                    //{ timeLeft = ApplyPenalty(timeLeft, 2);}
                    //Console.ReadKey();
                    //break;

                    case 2:
                        if (riddleSolved == true) { break;}
                        riddleSolved = SolveRiddle();
                        if (riddleSolved == false) { timeLeft = ApplyPenalty(timeLeft, 2); }
                        else { riddleSolved = true; }
                        Console.ReadKey();
                        break;

                    case 3:
                        if (!GearsCodeSolved)
                        { GearsCodeSolved = GearsCode(); }
                        if (!GearsCodeSolved)
                            { timeLeft = ApplyPenalty(timeLeft, 2);}
                            Console.ReadKey();
                            break;

                        case 4:
                            if (!Mazeexit)
                            { Mazeexit = MazeExit(); }
                        if (!Mazeexit)
                        { timeLeft = ApplyPenalty(timeLeft, 2); }
                        Console.ReadKey();
                        break;

                    case 7:
                        timeLeft = ApplyPenalty(timeLeft, 1);
                        ShowColoredText("1 life inserted, press enter to spin.",ConsoleColor.Magenta);
                        Console.ReadKey() ;
                       resultsSlots = gamblingSlotsShow();
                        if (resultsSlots == 777) { timeLeft = ApplyPenalty(timeLeft, -50); }
                        if (resultsSlots == 666) { timeLeft = ApplyPenalty(timeLeft, 30); }
                        if (resultsSlots == 999) { timeLeft = ApplyPenalty(timeLeft, -20); }
                        Console.ReadKey();
                        break;

                    case 9:
                        escaped = Finaldoor(keypadSolved, riddleSolved, GearsCodeSolved, Mazeexit);
                        if (escaped == false) { timeLeft = ApplyPenalty(timeLeft, 1); Console.ReadKey(); }
                        else { escaped = true; }
                        break;
                    default:
                        ShowColoredText("Not a valid input.", ConsoleColor.DarkRed, true);
                        Console.ReadKey();
                        break;
                }
            } while (escaped == false && timeLeft !=0 );
            if (timeLeft > 0) 
            {
                Console.WriteLine();
                ShowColoredText("You escaped!", ConsoleColor.DarkGreen, true);
            }

            else 
            {
                Console.WriteLine();
                ShowColoredText("Time is up. The door remains locked.", ConsoleColor.Red, true);
            }

            ShowColoredText("Press any key to exit...", ConsoleColor.Gray, true);
            Console.ReadKey();
        }       
    }
}
