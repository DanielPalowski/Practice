using static System.Net.Mime.MediaTypeNames;

namespace Practice
{

    //Udělat program kde při každém zapnutí programu se zvedne hodnota v souboru o 1, pokud soubor neexistuje vytvoří se a hodnota bude 1
    //Počet spuštění se vypíše do konzole. Zkusit si nastavit konfiguraci projektu, konfigurace se uloží a poté se vždy zapne s zapnutím projektu
    // 

    internal class FileWorker
    {
        private int runCount;
        private static string directoryPath = Path.Combine(AppContext.BaseDirectory, "CsharpProjectDatabase");
        private static string filePath = Path.Combine(directoryPath, "FileDatabase.txt");
        private bool menuLoop = true;
        private string[] fileTextStarter =
        {
            "********************************************************************************",
            "|                                  PROJECT FILE                                |",
            "********************************************************************************",
            "|                                  USER CONFIG                                 |",
            "********************************************************************************",
            "File ran : ",
            "Background color : ",
            "Font color : ",
            "Console window size : ",
            "Console title : ",
            "********************************************************************************"
        };
        private int maxWidth = Console.LargestWindowWidth;
        private int maxHeight = Console.LargestWindowHeight;

        public void VisiterCalculater()
        {
            string[] fileLine = File.ReadAllLines(filePath);
            string runCountScrape = fileLine.FirstOrDefault(l => l.StartsWith("File ran :"));
            if (runCountScrape != null)
            {
                string runCountValueStr = runCountScrape.Split(':')[1].Trim();
                int.TryParse(runCountValueStr, out int runCountValue);
                runCount = runCountValue;
                runCount++;
                int index = Array.FindIndex(fileLine, l => l.StartsWith("File ran :"));
                fileLine[index] = $"File ran : {runCount}";
                File.WriteAllLines(filePath, fileLine);
            }
        }
        public void ConfigBackgroundColor()
        {
            string[] fileLine = File.ReadAllLines(filePath);
            string backgroundScrape = fileLine.FirstOrDefault(l => l.StartsWith("Background color :"));
            if (backgroundScrape != null)
            {
                string backgroundValueStr = backgroundScrape.Split(":")[0].Trim();
                Enum.TryParse(backgroundValueStr, out ConsoleColor backgroundValue);
                Console.BackgroundColor = backgroundValue;
                Console.Clear();
            }
        }
        public void ConfigFontColor()
        {
            string[] fileLine = File.ReadAllLines(filePath);
            string fontScrape = fileLine.FirstOrDefault(l => l.StartsWith("Font color :"));
            if (fontScrape != null)
            {
                string fontScrapeStr = fontScrape.Split(":")[1].Trim();
                Enum.TryParse(fontScrapeStr, out ConsoleColor fontScrapeValue);
                Console.ForegroundColor = fontScrapeValue;
                Console.Clear();
            }
        }
        public void ConfigConsoleSize()
        {
            string[] fileLine = File.ReadAllLines(filePath);
            string sizeScrap = fileLine.FirstOrDefault(l => l.StartsWith("Console window size :"));
            if (sizeScrap != null)
            {
                string sizeScrapeStr = sizeScrap.Split(":")[1].Trim();
            }
        }

        public void UserHubFileDoesntExist()
        {
            do
            {
                Console.WriteLine("********************************************************************************");
                Console.WriteLine("|                          Welcome to my File project                          |");
                Console.WriteLine("********************************************************************************");
                Console.WriteLine("I can tell that you are here for the first time, please enter you configurations");
                Console.WriteLine("********************************************************************************");
                Console.WriteLine("1. Set background color");
                Console.WriteLine("2. Set font color");
                Console.WriteLine("3. Set console window size");
                Console.WriteLine("4. Set your console title");
                Console.WriteLine("5. Exit");
                Console.WriteLine("********************************************************************************");
                string userChoiceStr = Console.ReadLine();
                if (int.TryParse(userChoiceStr, out int userChoice) && userChoiceStr != null)
                {
                    switch (userChoice)
                    {

                        case 1:
                            FDEBacgroundColor();
                            break;
                        case 2:
                            FDEFontColor();
                            break;
                        case 3:
                            FDEConsoleSize();
                            break;
                        case 4:
                            FDEConsoleName();
                            break;
                        case 5:
                            menuLoop = false;
                            Console.Clear();
                            break;
                        default:
                            Console.WriteLine("Please choose one of the 1-4 numbers");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Wrong input !");
                    Thread.Sleep(500);
                    Console.Clear();
                }
            } while (menuLoop);
        }
        public void FDEBacgroundColor()
        {
            Console.Clear();
            Console.WriteLine("What color of a background do you want ? ");
            Console.WriteLine();
            foreach (ConsoleColor backgroundColor in Enum.GetValues(typeof(ConsoleColor)))
            {
                Console.BackgroundColor = backgroundColor;
                Console.WriteLine($"Background color : {backgroundColor}");
            }
            string userColorInput = Console.ReadLine();
            if (Enum.TryParse(userColorInput, true, out ConsoleColor userColorChoice))
            {
                Console.BackgroundColor = userColorChoice;

                string[] changingColor = File.ReadAllLines(filePath);
                int index = Array.FindIndex(changingColor, l => l.StartsWith("Background color :"));
                changingColor[index] = $"Background color : {userColorChoice}";
                File.WriteAllLines(filePath, changingColor);
                Console.Clear();

            }
            else
            {
                Console.WriteLine("Invalid color name.");
            }
            Console.Clear();
        }
        public void FDEFontColor()
        {
            Console.Clear();
            Console.WriteLine("What color of a font do you want ? ");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (ConsoleColor fontColor in Enum.GetValues(typeof(ConsoleColor)))
            {
                Console.ForegroundColor = fontColor;
                Console.WriteLine($"Font color : {fontColor}");
            }
            string userFontInput = Console.ReadLine();
            if (Enum.TryParse(userFontInput, true, out ConsoleColor userFontChoice))
            {
                Console.ForegroundColor = userFontChoice;

                string[] changingColor = File.ReadAllLines(filePath);
                int index = Array.FindIndex(changingColor, l => l.StartsWith("Font color :"));
                changingColor[index] = $"Font color : {userFontChoice}";
                File.WriteAllLines(filePath, changingColor);
            }
            else
            {
                Console.WriteLine("Font color doesnt exist !");
            }
            Console.Clear();
        }
        public void FDEConsoleSize()
        {
            Console.Clear();
            Console.WriteLine("Write a X and Y numbers to change window size : ");
            Console.WriteLine($"Max width: {maxWidth}");
            Console.WriteLine($"Max height: {maxHeight}");
            Console.WriteLine("X: ");
            string userWindowInputX = Console.ReadLine();
            Console.WriteLine("Y: ");
            string userWindowInputY = Console.ReadLine();
            if (int.TryParse(userWindowInputX, out int userWindowChoiceX) && int.TryParse(userWindowInputY, out int userWindowChoiceY))
            {
                Console.SetWindowSize(userWindowChoiceX, userWindowChoiceY);

                string[] consoleSize = File.ReadAllLines(filePath);
                int index = Array.FindIndex(consoleSize, l => l.StartsWith("Console window size :"));
                consoleSize[index] = $"Console window size : {userWindowChoiceX},{userWindowChoiceY}";
                File.WriteAllLines(filePath , consoleSize);
            }
            else
            {
                Console.WriteLine("Wrong input !");
            }
            Console.Clear();
        }
        public void FDEConsoleName()
        {
            Console.Clear();
            Console.WriteLine("Write a name that you want your console to be called");
            Console.WriteLine();
            string userNameInput = Console.ReadLine();
            Console.Title = userNameInput;
            Console.Clear();
        }
        public void WriteToFile()
        {
            CheckingDirectoryExistence();
            CheckingFileExistence();
            Thread.Sleep(500);
            Console.Clear();
            VisiterCalculater();
            ConfigBackgroundColor();
            ConfigFontColor();
            do
            {
                Console.WriteLine("BaseDirectory:");
                Console.WriteLine(directoryPath);
                string[] text = File.ReadAllLines(filePath);
                foreach (string line in text)
                {
                    Console.WriteLine(line);

                }
                Console.WriteLine("1. Edit this file");
                Console.WriteLine("2. Exit");
                string userInput = Console.ReadLine();
                if(int.TryParse(userInput, out int userInputValue))
                {
                    switch(userInputValue)
                    {
                        case 1:
                            Console.Clear();
                            UserHubFileDoesntExist();
                            menuLoop = true;
                            break;
                        case 2:
                            menuLoop = false;
                            break;
                        default:
                            Console.WriteLine("Wrong input");
                            Thread.Sleep(1000);
                            Console.Clear();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Wrong input");
                    Thread.Sleep(1000);
                    Console.Clear();
                }
            }
            while (menuLoop);
        }
        public void FileStructure()
        {
            File.WriteAllLines(filePath, fileTextStarter);
        }
        public void CheckingFileExistence()
        {
            if (File.Exists(filePath))
            {
                Console.WriteLine("File exists");
            }
            else
            {
                try
                {

                    FileStructure();
                    UserHubFileDoesntExist();
                    Console.WriteLine("File created successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"File cannot be created: {ex.Message}");
                }
            }
        }
        public void CheckingDirectoryExistence()
        {
            if (Directory.Exists(directoryPath))
            {
                Console.WriteLine("Directory exists");
            }
            else
            {
                try
                {
                    Directory.CreateDirectory(directoryPath);
                    Console.WriteLine("Directory created successfully");
                }
                catch
                {
                    Console.WriteLine("Directory cannot be created !");
                }
            }
        }
    }
}
