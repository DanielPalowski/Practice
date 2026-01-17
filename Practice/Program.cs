using System;
using System.Diagnostics;
using System.Linq.Expressions;
namespace Practice



{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //TemperatureConvertorStarter(); 
            //NumberAnalyzerStarter();
            //PasswordValidationStarter();
            //StudentGradesStarter();
            //FileWorkerStarter();
            await APICallerStarter();
        }
        public static void TemperatureConvertorStarter()
        {
            TemperatureConvertor TemperatureConvertor = new TemperatureConvertor();
            string Temperature = TemperatureConvertor.TemperatureConverter().ToString();
            Console.WriteLine(Temperature);
        }
        public static void NumberAnalyzerStarter()
        {
            NumberAnalyzer numberAnalyzer = new NumberAnalyzer();
            numberAnalyzer.NumberAnalyzerHUB();
        }
        public static void PasswordValidationStarter()
        {
            PasswordValidation passwordValidation = new PasswordValidation();
            passwordValidation.PasswordValidationHUB();
        }
        public static void StudentGradesStarter()
        {
            StudentGrades studentGrades = new StudentGrades();
            studentGrades.studentHub();
        }
        public static void FileWorkerStarter()
        {
            FileWorker fileWorker = new FileWorker();
            fileWorker.WriteToFile();
        }
        public static async Task APICallerStarter()
        {
            APICaller aPICaller = new APICaller();
            await aPICaller.MainCallerAsync();
        }

    }
}
 
