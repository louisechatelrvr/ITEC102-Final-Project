using System;
using System.IO;

// NumSys Pro: Number System Learning Assistant
// Modes: Calculator (free use), Learning (player, quizzes, levels, saved progress), Credits
class NumSys
{
    // ===== Shared data (every method can use these) =====
    const string Digits = "0123456789ABCDEF";
    const string Bar = "============================================================";
    static int[] bases = { 2, 8, 10, 16 };
    static Random rng = new Random();

    // The player that is currently loaded from a save slot
    static int currentSlot = 0;
    static string playerName = "";
    static int level = 1;
    static int exp = 0;
    static int quizzesPlayed = 0;
    static int quizzesWon = 0;
    static int questionsAnswered = 0;
    static int questionsCorrect = 0;


    // =====================================================
    //  MAIN: front page
    // =====================================================
    static void Main()
    {
        Directory.CreateDirectory("saves");   // folder where the save slots are kept

        Console.WriteLine(Bar);
        CenterRow("Welcome to NUMSYS PRO!");
        CenterRow("Your Number System Learning Assistant");
        Console.WriteLine(Bar);
        Console.WriteLine();

        string choice = "";

        while (choice != "q")
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(Bar);
            Row("MAIN MENU");
            Row("Choose how you want to use NumSys Pro:");
            Row("Calculator = free conversions, no player needed", ConsoleColor.Cyan);
            Row("Learning   = quizzes, levels, and saved progress", ConsoleColor.Green);
            Row("Credits    = meet the developers", ConsoleColor.Yellow);
            Row("Quit       = exit the program", ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(Bar);
            Console.ResetColor();

            Buttons(new string[] { "1", "2", "3", "Q" },
                    new string[] { "Calculator", "Learning", "Credits", "Quit" },
                    new ConsoleColor[] { ConsoleColor.Cyan, ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Red });

            choice = AskChoice("Type 1, 2, 3, or Q and press Enter: ", new string[] { "1", "2", "3", "q" });

            if (choice == "1") { RunCalculator(); }
            else if (choice == "2") { RunLearning(); }
            else if (choice == "3") { ShowCredits(); }
        }

        // Goodbye screen
        Console.WriteLine(Bar);
        CenterRow("Thank you for using NumSysPro!");
        CenterRow("");
        CenterRow("Khalil Louisechatel Rivera");
        CenterRow("Semperkin R. Escala");
        CenterRow("Lizeth Ann E. Ebeya");
        Console.WriteLine(Bar);
    }


    // =====================================================
    //  CALCULATOR MODE (no player needed)
    // =====================================================
    static void RunCalculator()
    {
        string choice = "";

        do
        {
            int fromBase = AskBase("STEP 1: What base to CONVERT FROM?");
            int toBase = AskBase("STEP 2: What base to CONVERT TO?");

            choice = "r";

            while (choice == "r")
            {
                string inputNum = AskNumber(fromBase);
                long number = ParseNumber(inputNum, fromBase);

                // Show the process, then the result
                ShowProcess(inputNum, fromBase, number, toBase);

                string result = ToBase(number, toBase);
                ColorBox(ConsoleColor.Green,
                         "Conversion RESULT:",
                         inputNum + " (" + BaseName(fromBase) + ")",
                         "= " + result + " (" + BaseName(toBase) + ")");
                Console.WriteLine();

                Pause();

                // What next?
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(Bar);
                Row("WHAT'S NEXT, USER?");
                Row("Retry     = same bases but new number", ConsoleColor.Green);
                Row("New Bases = choose new bases", ConsoleColor.Blue);
                Row("Main Menu = back to the main menu", ConsoleColor.Red);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(Bar);
                Console.ResetColor();

                Buttons(new string[] { "R", "N", "M" },
                        new string[] { "Retry", "New Bases", "Main Menu" },
                        new ConsoleColor[] { ConsoleColor.Green, ConsoleColor.Blue, ConsoleColor.Red });

                choice = AskChoice("Type R, N, or M and press Enter: ", new string[] { "r", "n", "m" });
            }
        } while (choice != "m");
    }

    // Asks for a base (2, 8, 10, or 16) and returns it
    static int AskBase(string title)
    {
        ColorBox(ConsoleColor.Yellow, title, "Please choose a number system:");
        ShowBaseButtons();
        string choice = AskChoice("Type 2, 8, 10, or 16 and press Enter: ", new string[] { "2", "8", "10", "16" });
        return int.Parse(choice);
    }

    // Asks for a number until it is valid for the base; returns the text in capital letters
    static string AskNumber(int numBase)
    {
        while (true)
        {
            Box("Enter a " + BaseName(numBase) + " number",
                "Use only " + GuideText(numBase));
            Console.Write("Number: ");
            string text = ReadText().ToUpper();
            Console.WriteLine();

            if (ParseNumber(text, numBase) != -1)
            {
                return text;
            }

            Box("Invalid number!",
                "A " + BaseName(numBase) + " number can only use",
                GuideText(numBase) + ".",
                "The number must also not be too big.",
                "Please try again.");
            Console.WriteLine();
        }
    }


    // =====================================================
    //  LEARNING MODE: save slots
    // =====================================================
    static void RunLearning()
    {
        bool loaded = SelectSlot();

        if (loaded == true)
        {
            PlayerHub();
        }
    }

    // Lets the user pick a save slot. Returns true when a player is loaded.
    static bool SelectSlot()
    {
        // If there is no save at all, the user must create a player first
        bool anySave = false;
        for (int s = 1; s <= 3; s++)
        {
            if (SlotExists(s) == true)
            {
                anySave = true;
            }
        }

        if (anySave == false)
        {
            ColorBox(ConsoleColor.Yellow,
                     "NO SAVE FILE FOUND",
                     "Create your player to start learning!");
            Console.WriteLine();
            CreatePlayer(1);
            return true;
        }

        while (true)
        {
            ColorBox(ConsoleColor.Yellow,
                     "SAVE SLOTS",
                     "Choose which player to play:");
            Row("Slot 1: " + SlotSummary(1));
            Row("Slot 2: " + SlotSummary(2));
            Row("Slot 3: " + SlotSummary(3));
            Console.WriteLine(Bar);

            Buttons(new string[] { "1", "2", "3" },
                    new string[] { SlotName(1), SlotName(2), SlotName(3) },
                    new ConsoleColor[] { ConsoleColor.Green, ConsoleColor.Green, ConsoleColor.Green });

            Row("Pick an (empty) slot to create a new player.");
            Row("D = delete a slot     B = back to the main menu");
            Console.WriteLine(Bar);

            string choice = AskChoice("Type 1, 2, 3, D, or B and press Enter: ",
                                      new string[] { "1", "2", "3", "d", "b" });

            if (choice == "b")
            {
                return false;
            }
            else if (choice == "d")
            {
                DeleteSlot();
            }
            else
            {
                int slot = int.Parse(choice);

                if (SlotExists(slot) == true)
                {
                    LoadPlayer(slot);
                }
                else
                {
                    CreatePlayer(slot);
                }
                return true;
            }
        }
    }

    // Creates a new player in a slot
    static void CreatePlayer(int slot)
    {
        string name = "";

        while (name.Length == 0 || name.Length > 12)
        {
            ColorBox(ConsoleColor.Yellow,
                     "CREATE YOUR PLAYER",
                     "Enter a player name (1 to 12 characters).");
            Console.Write("Player name: ");
            name = ReadText();
            Console.WriteLine();

            if (name.Length == 0 || name.Length > 12)
            {
                Box("Invalid name!", "Use 1 to 12 characters. Please try again.");
                Console.WriteLine();
            }
        }

        currentSlot = slot;
        playerName = name;
        level = 1;
        exp = 0;
        quizzesPlayed = 0;
        quizzesWon = 0;
        questionsAnswered = 0;
        questionsCorrect = 0;

        SavePlayer();

        ColorBox(ConsoleColor.Green,
                 "Player created! Welcome, " + playerName + "!",
                 "Your progress is saved in slot " + slot + ".");
        Console.WriteLine();
    }

    // Deletes a save slot (asks to confirm first)
    static void DeleteSlot()
    {
        string choice = AskChoice("Which slot do you want to delete? (1, 2, 3, or B to cancel): ",
                                  new string[] { "1", "2", "3", "b" });

        if (choice == "b")
        {
            return;
        }

        int slot = int.Parse(choice);

        if (SlotExists(slot) == false)
        {
            Box("Nothing to delete!", "That slot is already empty.");
            Console.WriteLine();
            return;
        }

        string confirm = AskChoice("Delete " + SlotName(slot) + "? This cannot be undone. (Y/N): ",
                                   new string[] { "y", "n" });

        if (confirm == "y")
        {
            File.Delete(SlotPath(slot));
            ColorBox(ConsoleColor.Red, "Slot " + slot + " was deleted.");
            Console.WriteLine();
        }
    }

    // The file name of a slot
    static string SlotPath(int slot)
    {
        return "saves/slot" + slot + ".txt";
    }

    // Reads a slot file. Returns null if the slot is empty or damaged.
    static string[] ReadSlot(int slot)
    {
        string path = SlotPath(slot);

        if (File.Exists(path) == false)
        {
            return null;
        }

        string[] lines = File.ReadAllLines(path);

        if (lines.Length < 7)
        {
            return null;
        }

        return lines;
    }

    static bool SlotExists(int slot)
    {
        return ReadSlot(slot) != null;
    }

    // Player name of a slot, or "(empty)"
    static string SlotName(int slot)
    {
        string[] lines = ReadSlot(slot);

        if (lines == null)
        {
            return "(empty)";
        }
        return lines[0];
    }

    // Name and level of a slot, or "(empty)"
    static string SlotSummary(int slot)
    {
        string[] lines = ReadSlot(slot);

        if (lines == null)
        {
            return "(empty)";
        }
        return lines[0] + " - Level " + lines[1];
    }

    // Saves the current player to the current slot
    static void SavePlayer()
    {
        string[] lines = new string[]
        {
            playerName,
            "" + level,
            "" + exp,
            "" + quizzesPlayed,
            "" + quizzesWon,
            "" + questionsAnswered,
            "" + questionsCorrect
        };

        File.WriteAllLines(SlotPath(currentSlot), lines);
    }

    // Loads a slot into the current player
    static void LoadPlayer(int slot)
    {
        string[] lines = ReadSlot(slot);

        currentSlot = slot;
        playerName = lines[0];
        int.TryParse(lines[1], out level);
        int.TryParse(lines[2], out exp);
        int.TryParse(lines[3], out quizzesPlayed);
        int.TryParse(lines[4], out quizzesWon);
        int.TryParse(lines[5], out questionsAnswered);
        int.TryParse(lines[6], out questionsCorrect);

        if (level < 1)
        {
            level = 1;
        }
    }


    // =====================================================
    //  LEARNING MODE: player home screen
    // =====================================================
    static void PlayerHub()
    {
        string choice = "";

        while (choice != "b")
        {
            ShowPlayerCard();

            Buttons(new string[] { "1", "B" },
                    new string[] { "Start Quiz", "Back" },
                    new ConsoleColor[] { ConsoleColor.Green, ConsoleColor.Red });

            choice = AskChoice("Type 1 to start a quiz or B to go back: ", new string[] { "1", "b" });

            if (choice == "1")
            {
                RunQuiz();
            }
        }
    }

    // EXP needed to go from one level to the next (it grows as the level goes up)
    static int ExpNeeded(int forLevel)
    {
        return 100 + (forLevel - 1) * 50;
    }

    // Shows the player's stats and feedback
    static void ShowPlayerCard()
    {
        int needed = ExpNeeded(level);

        int winRate = 0;
        if (quizzesPlayed > 0)
        {
            winRate = quizzesWon * 100 / quizzesPlayed;
        }

        int accuracy = 0;
        if (questionsAnswered > 0)
        {
            accuracy = questionsCorrect * 100 / questionsAnswered;
        }

        // EXP bar made of # and -
        int filled = exp * 20 / needed;
        string expBar = "";
        for (int i = 0; i < 20; i++)
        {
            if (i < filled)
            {
                expBar = expBar + "#";
            }
            else
            {
                expBar = expBar + "-";
            }
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(Bar);
        Row("PLAYER HOME: " + playerName);
        Console.WriteLine(Bar);
        Console.ResetColor();

        Row("LEVEL " + level);
        Row("EXP " + exp + "/" + needed + " [" + expBar + "]");
        Row("");
        Row("Quizzes played  : " + quizzesPlayed);
        Row("Quizzes won     : " + quizzesWon);
        Row("Win rate        : " + winRate + "%");
        Row("Questions right : " + questionsCorrect + "/" + questionsAnswered + " (" + accuracy + "%)");
        Console.WriteLine(Bar);

        // Feedback based on the stats
        Console.ForegroundColor = ConsoleColor.Cyan;
        Row("FEEDBACK");

        if (quizzesPlayed == 0)
        {
            Row("Welcome, " + playerName + "! Take your first quiz to earn");
            Row("EXP. Start with Easy to learn the basics.");
        }
        else if (winRate >= 80)
        {
            Row("Outstanding! You are mastering number systems.");
            Row("Challenge yourself with the Hard difficulty.");
        }
        else if (winRate >= 60)
        {
            Row("Great work! You are getting the hang of it.");
            Row("Keep practicing to push your win rate even higher.");
        }
        else if (winRate >= 40)
        {
            Row("Good effort! You are on the right track.");
            Row("Use hints and review the steps to improve.");
        }
        else
        {
            Row("Keep going! Every mistake is a chance to learn.");
            Row("Try Easy and use hints to study the steps.");
        }

        Row("You need " + (needed - exp) + " more EXP to reach level " + (level + 1) + ".");
        Console.WriteLine(Bar);
        Console.ResetColor();
    }


    // =====================================================
    //  LEARNING MODE: quiz
    // =====================================================
    static void RunQuiz()
    {
        // ----- Choose a difficulty -----
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(Bar);
        Row("QUIZ SETUP: CHOOSE A DIFFICULTY");
        Row("5 random questions. Win with 3 or more correct!");
        Row("Easy   = numbers 1-31, one step (to/from decimal)", ConsoleColor.Green);
        Row("Medium = numbers 32-255, any base to any base", ConsoleColor.Yellow);
        Row("Hard   = numbers 256-4095, any base to any base", ConsoleColor.Red);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Row("Win EXP: Easy 30, Medium 50, Hard 80 (+20 perfect)");
        Console.WriteLine(Bar);
        Console.ResetColor();

        Buttons(new string[] { "1", "2", "3", "B" },
                new string[] { "Easy", "Medium", "Hard", "Back" },
                new ConsoleColor[] { ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Red, ConsoleColor.Gray });

        string difficultyChoice = AskChoice("Type 1, 2, 3, or B to go back: ", new string[] { "1", "2", "3", "b" });

        if (difficultyChoice == "b")
        {
            return;
        }

        int difficulty = int.Parse(difficultyChoice);

        // ----- Choose which base to learn -----
        ColorBox(ConsoleColor.Yellow,
                 "QUIZ SETUP: WHICH BASE DO YOU WANT TO LEARN?",
                 "Pick the base you want to convert FROM.",
                 "Type A to practice ALL bases (random each question).");
        ShowBaseButtons();

        string baseChoice = AskChoice("Type 2, 8, 10, 16, A for all, or B to go back: ",
                                      new string[] { "2", "8", "10", "16", "a", "b" });

        if (baseChoice == "b")
        {
            return;
        }

        int chosenBase = 0;   // 0 means "all bases"
        if (baseChoice != "a")
        {
            chosenBase = int.Parse(baseChoice);
        }

        // The size of the numbers depends on the difficulty
        int minValue = 1;
        int maxValue = 31;
        if (difficulty == 2)
        {
            minValue = 32;
            maxValue = 255;
        }
        else if (difficulty == 3)
        {
            minValue = 256;
            maxValue = 4095;
        }

        // ----- The 5 questions -----
        int hintsLeft = 2;
        int correctCount = 0;
        long[] usedValues = new long[5];

        for (int q = 1; q <= 5; q++)
        {
            // Pick the bases for this question
            int fromBase = chosenBase;
            if (chosenBase == 0)
            {
                fromBase = bases[rng.Next(4)];
            }

            int toBase = 10;
            if (difficulty == 1)
            {
                // Easy: only one step (to decimal, or from decimal)
                if (fromBase == 10)
                {
                    int[] easyTargets = { 2, 8, 16 };
                    toBase = easyTargets[rng.Next(3)];
                }
            }
            else
            {
                toBase = fromBase;
                while (toBase == fromBase)
                {
                    toBase = bases[rng.Next(4)];
                }
            }

            // Pick a random number that was not used earlier in this quiz
            long value = 0;
            bool repeated = true;
            while (repeated == true)
            {
                value = rng.Next(minValue, maxValue + 1);
                repeated = false;
                for (int k = 0; k < q - 1; k++)
                {
                    if (usedValues[k] == value)
                    {
                        repeated = true;
                    }
                }
            }
            usedValues[q - 1] = value;

            string questionText = ToBase(value, fromBase);

            // Ask until the user gives a valid answer
            long answer = -1;
            string answerText = "";
            bool answered = false;

            while (answered == false)
            {
                ColorBox(ConsoleColor.Cyan,
                         "QUESTION " + q + " OF 5 (" + DifficultyName(difficulty) + ")   Hints left: " + hintsLeft,
                         "Convert " + questionText + " (" + BaseName(fromBase) + ") to " + BaseName(toBase) + ".");
                Console.Write("Your answer (or type H for a hint): ");
                string input = ReadText().ToUpper();
                Console.WriteLine();

                if (input == "H")
                {
                    if (hintsLeft > 0)
                    {
                        hintsLeft--;
                        ShowHint(fromBase, toBase, value);
                    }
                    else
                    {
                        Box("No hints left!", "You already used both hints in this quiz.");
                        Console.WriteLine();
                    }
                }
                else
                {
                    answer = ParseNumber(input, toBase);

                    if (answer == -1)
                    {
                        Box("Invalid answer!",
                            "A " + BaseName(toBase) + " number can only use",
                            GuideText(toBase) + ".",
                            "Please try again.");
                        Console.WriteLine();
                    }
                    else
                    {
                        answerText = input;
                        answered = true;
                    }
                }
            }

            // Check the answer
            questionsAnswered++;

            if (answer == value)
            {
                correctCount++;
                questionsCorrect++;
                ColorBox(ConsoleColor.Green, "CORRECT! Great job!");
                Console.WriteLine();
            }
            else
            {
                // A wrong answer shows the proper calculation
                ColorBox(ConsoleColor.Red,
                         "NOT QUITE! Here is the proper calculation:",
                         "Your answer: " + answerText);
                Console.WriteLine();
                ShowProcess(questionText, fromBase, value, toBase);
                ColorBox(ConsoleColor.Green,
                         "The correct answer is " + ToBase(value, toBase) + " (" + BaseName(toBase) + ")");
                Console.WriteLine();
            }

            Pause();
        }

        // ----- Results, EXP, and level ups -----
        quizzesPlayed++;

        bool won = correctCount >= 3;
        int gained = 0;

        if (won == true)
        {
            quizzesWon++;

            gained = 30;
            if (difficulty == 2)
            {
                gained = 50;
            }
            else if (difficulty == 3)
            {
                gained = 80;
            }

            if (correctCount == 5)
            {
                gained = gained + 20;   // bonus for a perfect score
            }

            exp = exp + gained;
        }

        int levelsGained = 0;
        while (exp >= ExpNeeded(level))
        {
            exp = exp - ExpNeeded(level);
            level++;
            levelsGained++;
        }

        SavePlayer();

        if (won == true)
        {
            ColorBox(ConsoleColor.Green,
                     "QUIZ COMPLETE: YOU WIN!",
                     "Score: " + correctCount + " / 5",
                     "EXP earned: +" + gained);
        }
        else
        {
            ColorBox(ConsoleColor.Red,
                     "QUIZ COMPLETE: NOT THIS TIME",
                     "Score: " + correctCount + " / 5",
                     "Get 3 or more correct to win and earn EXP.");
        }

        if (levelsGained > 0)
        {
            ColorBox(ConsoleColor.Yellow,
                     "LEVEL UP!",
                     "You are now level " + level + "!");
        }

        Console.WriteLine();
        Pause();
    }

    static string DifficultyName(int difficulty)
    {
        if (difficulty == 1) { return "Easy"; }
        if (difficulty == 2) { return "Medium"; }
        return "Hard";
    }

    // A hint shows a worked EXAMPLE of the same kind of conversion (not the real question)
    static void ShowHint(int fromBase, int toBase, long questionValue)
    {
        long example = 13;
        if (questionValue == 13)
        {
            example = 14;
        }
        string exampleText = ToBase(example, fromBase);

        ColorBox(ConsoleColor.Cyan,
                 "HINT: here is an EXAMPLE (not your question)",
                 "Convert " + exampleText + " (" + BaseName(fromBase) + ") to " + BaseName(toBase) + ".");
        Console.WriteLine();

        ShowProcess(exampleText, fromBase, example, toBase);

        ColorBox(ConsoleColor.Cyan,
                 "Example answer: " + ToBase(example, toBase) + ". Now try your own question!");
        Console.WriteLine();
    }


    // =====================================================
    //  CREDITS
    // =====================================================
    static void ShowCredits()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(Bar);
        CenterRow("CREDITS");
        Console.WriteLine(Bar);
        CenterRow("NumSys Pro: Number System Learning Assistant");
        CenterRow("");
        CenterRow("Developed by:");
        CenterRow("Khalil Louisechatel Rivera");
        CenterRow("Semperkin R. Escala");
        CenterRow("Lizeth Ann E. Ebeya");
        CenterRow("");
        CenterRow("Laguna State Polytechnic University");
        CenterRow("College of Computer Studies");
        Console.WriteLine(Bar);
        Console.ResetColor();

        Pause();
    }


    // =====================================================
    //  CONVERSION TOOLS (used by every mode)
    // =====================================================

    // Value of one character: 0-9, A-F (or a-f). Returns -1 if it is not a digit.
    static int DigitValue(char c)
    {
        if (c >= '0' && c <= '9') { return c - '0'; }
        if (c >= 'A' && c <= 'F') { return c - 'A' + 10; }
        if (c >= 'a' && c <= 'f') { return c - 'a' + 10; }
        return -1;
    }

    // Turns text in the given base into a number. Returns -1 if the text is not valid.
    static long ParseNumber(string text, int numBase)
    {
        if (text.Length == 0)
        {
            return -1;
        }

        long number = 0;

        for (int i = 0; i < text.Length; i++)
        {
            int digit = DigitValue(text[i]);

            if (digit == -1 || digit >= numBase)
            {
                return -1;
            }
            if (number > 100000000000000000)
            {
                return -1;   // too big
            }

            number = number * numBase + digit;
        }

        return number;
    }

    // Turns a number into text in the given base (by dividing and collecting remainders)
    static string ToBase(long number, int numBase)
    {
        string result = "";
        long temp = number;

        do
        {
            int remainder = (int)(temp % numBase);
            result = Digits[remainder] + result;   // each new remainder goes in front
            temp = temp / numBase;
        } while (temp > 0);

        return result;
    }

    static string BaseName(int numBase)
    {
        if (numBase == 2) { return "binary"; }
        if (numBase == 8) { return "octal"; }
        if (numBase == 10) { return "decimal"; }
        return "hexadecimal";
    }

    static string GuideText(int numBase)
    {
        if (numBase == 2) { return "0 and 1"; }
        if (numBase == 8) { return "digits 0 to 7"; }
        if (numBase == 10) { return "digits 0 to 9"; }
        return "digits 0 to 9 and letters A to F";
    }

    // Shows the whole process: to decimal first, then from decimal
    static void ShowProcess(string text, int fromBase, long number, int toBase)
    {
        if (fromBase != 10)
        {
            ShowToDecimalSteps(text, fromBase, number);
        }
        if (toBase != 10)
        {
            ShowFromDecimalSteps(number, toBase);
        }
    }

    // Shows: digit x base^position
    static void ShowToDecimalSteps(string text, int fromBase, long number)
    {
        ColorBox(ConsoleColor.Yellow, "Convert TO DECIMAL process: (digit x base^position)");

        for (int i = 0; i < text.Length; i++)
        {
            int digit = DigitValue(text[i]);
            int position = text.Length - 1 - i;

            // Find base^position by multiplying
            long place = 1;
            for (int j = 0; j < position; j++)
            {
                place = place * fromBase;
            }

            long value = digit * place;
            Console.WriteLine(text[i] + " x " + fromBase + "^" + position + " = " + value);
        }

        Console.WriteLine("Total = " + number);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(Bar);
        Console.ResetColor();
        Console.WriteLine();
    }

    // Shows: repeated division by the target base
    static void ShowFromDecimalSteps(long number, int toBase)
    {
        ColorBox(ConsoleColor.Yellow, "FROM DECIMAL (divide by " + toBase + " until the quotient is 0)");

        long temp = number;

        do
        {
            long quotient = temp / toBase;
            long remainder = temp % toBase;

            Console.WriteLine(temp + " / " + toBase + " = " + quotient + " remainder " + Digits[(int)remainder]);

            temp = quotient;
        } while (temp > 0);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Row("Finally, read the remainders from bottom to top.");
        Console.WriteLine(Bar);
        Console.ResetColor();
        Console.WriteLine();
    }


    // =====================================================
    //  SCREEN AND INPUT TOOLS
    // =====================================================

    // One line of text inside the box walls
    static void Row(string text)
    {
        Console.WriteLine("| " + text.PadRight(56) + " |");
    }

    // The same, in a color
    static void Row(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Row(text);
        Console.ResetColor();
    }

    // Centered text inside the box walls
    static void CenterRow(string text)
    {
        Row(Center(text, 56));
    }

    // Puts spaces on both sides of the text so it sits in the middle
    static string Center(string text, int width)
    {
        int left = (width - text.Length) / 2;
        if (left < 0)
        {
            left = 0;
        }

        int right = width - text.Length - left;
        if (right < 0)
        {
            right = 0;
        }

        return new string(' ', left) + text + new string(' ', right);
    }

    // A box with ===== above and below the text lines
    static void Box(params string[] lines)
    {
        Console.WriteLine(Bar);
        for (int i = 0; i < lines.Length; i++)
        {
            Row(lines[i]);
        }
        Console.WriteLine(Bar);
    }

    // The same box, in a color
    static void ColorBox(ConsoleColor color, params string[] lines)
    {
        Console.ForegroundColor = color;
        Box(lines);
        Console.ResetColor();
    }

    // Draws a row of buttons next to each other (colors can be null for the default color)
    static void Buttons(string[] keys, string[] labels, ConsoleColor[] colors)
    {
        for (int line = 0; line < 4; line++)
        {
            for (int b = 0; b < keys.Length; b++)
            {
                string piece = "";

                if (line == 0 || line == 3)
                {
                    piece = "+------------+";
                }
                else if (line == 1)
                {
                    piece = "|" + Center("[" + keys[b] + "]", 12) + "|";
                }
                else
                {
                    piece = "|" + Center(labels[b], 12) + "|";
                }

                if (colors != null)
                {
                    Console.ForegroundColor = colors[b];
                }

                if (b < keys.Length - 1)
                {
                    Console.Write(piece + "  ");
                }
                else
                {
                    Console.WriteLine(piece);
                }
            }
        }

        Console.ResetColor();
    }

    // The four base buttons used in the calculator and the quiz setup
    static void ShowBaseButtons()
    {
        Buttons(new string[] { "2", "8", "10", "16" },
                new string[] { "Binary", "Octal", "Decimal", "Hexadecimal" },
                null);
    }

    // Reads a line of text (never null, no spaces at the ends)
    static string ReadText()
    {
        string text = Console.ReadLine();

        if (text == null)
        {
            text = "";
        }
        return text.Trim();
    }

    // Asks until the user types one of the allowed choices (not case sensitive)
    static string AskChoice(string prompt, string[] allowed)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadText().ToLower();
            Console.WriteLine();

            for (int i = 0; i < allowed.Length; i++)
            {
                if (input == allowed[i])
                {
                    return input;
                }
            }

            Box("Invalid choice!", "Please type one of the options shown.");
            Console.WriteLine();
        }
    }

    // Waits for Enter so the user can read the screen
    static void Pause()
    {
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
        Console.WriteLine();
    }
}
