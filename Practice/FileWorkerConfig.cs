using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class FileWorkerConfig : FileWorker
    {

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
                string backgroundValueStr = backgroundScrape.Split(":")[1].Trim();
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
                if (sizeScrapeStr != null && sizeScrapeStr != "")
                {
                    string sizeX = sizeScrapeStr.Split(",")[0].Trim();
                    string sizeY = sizeScrapeStr.Split(",")[1].Trim();
                    int.TryParse(sizeX, out int X);
                    int.TryParse(sizeY, out int Y);
                    Console.SetWindowSize(X, Y);
                }
               
            }
        }
        public void ConfigConsoleName()
        {
            string[] fileLine = File.ReadAllLines(filePath);
            string nameScrap = fileLine.FirstOrDefault(l => l.StartsWith("Console title :"));
            if (nameScrap != null)
            {
                string nameScrapStr = nameScrap.Split(":")[1].Trim();
                Console.Title = nameScrapStr;
            }
        }
    }
}
