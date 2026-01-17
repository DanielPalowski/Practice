using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class FileWorkerFDE : FileWorker
    {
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
                File.WriteAllLines(filePath, consoleSize);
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
            string[] fileLine = File.ReadAllLines(filePath);
            int index = Array.FindIndex(fileLine, l => l.StartsWith("Console title :"));
            fileLine[index] = $"Console title : {userNameInput}";
            File.WriteAllLines(filePath, fileLine);
            Console.Clear();
        }
    }
}
