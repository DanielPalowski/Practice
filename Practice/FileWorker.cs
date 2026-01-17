using static System.Net.Mime.MediaTypeNames;

namespace Practice
{

    //Udělat program kde při každém zapnutí programu se zvedne hodnota v souboru o 1, pokud soubor neexistuje vytvoří se a hodnota bude 1
    //Počet spuštění se vypíše do konzole. Zkusit si nastavit konfiguraci projektu, konfigurace se uloží a poté se vždy zapne s zapnutím projektu
    // 

    internal class FileWorker
    {
        protected int runCount;
        protected static string directoryPath = Path.Combine(AppContext.BaseDirectory, "CsharpProjectDatabase");
        protected static string filePath = Path.Combine(directoryPath, "FileDatabase.txt");
        protected bool menuLoop = true;
        protected string[] fileTextStarter =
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
        protected string[] fileTextAlreadyExist =
        {
                "********************************************************************************",
                "|                          Welcome to my File project                          |",
                "********************************************************************************",
                "I can tell that you are here for the first time, please enter you configurations",
                "********************************************************************************",
                "1. Set background color",
                "2. Set font color",
                "3. Set console window size",
                "4. Set your console title",
                "5. Exit",
                "********************************************************************************"
        };

        protected int maxWidth = Console.LargestWindowWidth;
        protected int maxHeight = Console.LargestWindowHeight;

        public void UserHubFileDoesntExist()
        {
            do
            {
                foreach(string FileAETextInput in fileTextAlreadyExist)
                {
                    Console.WriteLine(FileAETextInput);
                }
                string userChoiceStr = Console.ReadLine();
                if (int.TryParse(userChoiceStr, out int userChoice) && userChoiceStr != null)
                {
                    FileWorkerFDE fileWorkerFDE = new FileWorkerFDE();
                    switch (userChoice)
                    {

                        case 1:
                            fileWorkerFDE.FDEBacgroundColor();
                            break;
                        case 2:
                            fileWorkerFDE.FDEFontColor();
                            break;
                        case 3:
                            fileWorkerFDE.FDEConsoleSize();
                            break;
                        case 4:
                            fileWorkerFDE.FDEConsoleName();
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

        public void WriteToFile()
        {
            FileWorkerCreatingFiles fileWorkerCreatingFiles = new FileWorkerCreatingFiles();
            fileWorkerCreatingFiles.CheckingDirectoryExistence();
            fileWorkerCreatingFiles.CheckingFileExistence();
            Thread.Sleep(500);
            Console.Clear();
            FileWorkerConfig fileWorkerConfig = new FileWorkerConfig();
            fileWorkerConfig.VisiterCalculater();
            fileWorkerConfig.ConfigBackgroundColor();
            fileWorkerConfig.ConfigFontColor();
            fileWorkerConfig.ConfigConsoleSize();
            fileWorkerConfig.ConfigConsoleName();
            do
            {
                FileAEStructure();
            }
            while (menuLoop);
        }
        public void FileAEStructure()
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
            if (int.TryParse(userInput, out int userInputValue))
            {
                switch (userInputValue)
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
        public void FileStructure()
        {
            File.WriteAllLines(filePath, fileTextStarter);
        }
    }
}
