using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class FileWorkerCreatingFiles : FileWorker
    {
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
