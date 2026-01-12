using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class StudentGrades
    {
        private Dictionary<string, int[]> studentNames = new Dictionary<string, int[]>
        {
            {"Daniel Palowski",[1,2,3] },
            {"Marek Palowski", [1,1,1]},
            {"Roman Palowski", [3,1,5] },
            {"Anna Palowska", [5,4,2] },
            {"Zofia Palowska", [4,1,1] }
        };
        public void studentHub()
        {
            bool loopValid = true;
            while(loopValid)
            {
                string userChoice = studentGradesMenu();
                if (int.TryParse(userChoice, out int userChoiceInt))
                {
                    switch(userChoiceInt)
                    {
                        case 1:
                            Console.Clear();
                            int averageGrade = StudentAverageGrade();
                            Console.WriteLine($"Students average grade is {averageGrade}");
                            break;
                        case 2:
                            Console.Clear();
                            float averageClassGrade = ClassAverageGrade();
                            Console.WriteLine($"Average grade of a class is {averageClassGrade}");
                            break;
                        case 3:
                            Console.Clear();
                            int highestGrade = ClassHighestGrade();
                            Console.WriteLine($"{highestGrade}");
                            break;
                        case 4:
                            Console.Clear();
                            int lowestGrade = ClassLowestGrade();
                            Console.WriteLine($"{lowestGrade}");
                            break;
                        case 5:
                            Console.Clear();
                            PassedStundets();
                            break;
                        default:
                            Console.WriteLine("That is not a valid option !");
                            return;
                    }
                    loopValid = false;
                }
                else
                {
                    Console.WriteLine("That is not a number !");
                    return;
                }
            }

        }
        public string studentGradesMenu()
        {
            Console.WriteLine("Welcome to School managment system !");
            Console.WriteLine("*************************************");
            Console.WriteLine("1. See student average grade ");
            Console.WriteLine("2. See average grade of a whole class");
            Console.WriteLine("3. See highest grade in a class");
            Console.WriteLine("4. See lowest grade in a class");
            Console.WriteLine("5. See passed students");
            string userChoice = Console.ReadLine();
            return userChoice;
        }

        public int StudentAverageGrade()
        {
            Console.WriteLine("Napiš žáka");
            string studentName = Console.ReadLine();
            Console.WriteLine("*************************");
            if (studentNames.TryGetValue(studentName, out int[] grades))
            {
                int sum = 0;
                Console.WriteLine($"{studentName} grades are: ");
                Console.WriteLine("*************************");
                foreach (int averageGrade in grades)
                {
                    Console.WriteLine(averageGrade);
                    sum += averageGrade;
                }
                Console.WriteLine("*************************");
                return sum / grades.Length;
            }
            else
            {
                Console.WriteLine("Student not found");
            }
            return 0;
        }
        public float ClassAverageGrade()
        {
            float sum = 0;
            int counting = 0;
            foreach(var averageClassGrade in studentNames.Values)
            {
                foreach(float grade in averageClassGrade)
                {
                    counting++;
                    sum += grade;
                }
            }
            return sum / counting;
        }
        public int ClassHighestGrade()
        {
            int lastHighestGrade = 0;
            foreach(int[] highestClassGrade in studentNames.Values)
            {
                foreach(int highestClassGradeInside in highestClassGrade)
                {
                    if(highestClassGradeInside > lastHighestGrade)
                    {
                        lastHighestGrade = highestClassGradeInside;
                    }
                }
            }
            return lastHighestGrade;
        }
        public int ClassLowestGrade() 
        {
            int lastLowestGrade = 99;
            foreach (int[] lowestClassGrade in studentNames.Values)
            {
                foreach (int lowestClassGradeInside in lowestClassGrade)
                {
                    if (lowestClassGradeInside < lastLowestGrade)
                    {
                        lastLowestGrade = lowestClassGradeInside;
                    }
                }
            }
            return lastLowestGrade;
        }
        public void PassedStundets()
        {
            float sum = 0;
            float passingGrade = 2;
            float counting = 0;
            foreach (var student in studentNames)
            {
                foreach(float studentGrade in student.Value)
                {
                    counting++;
                    sum += studentGrade;
                }
                float sumFinal = sum / counting;
                if(sumFinal <= passingGrade)
                {
                    Console.WriteLine($"Student: {student.Key} passed the exam with {sumFinal} average !");
                }
                sum = 0;
                counting = 0;

            }
            
        }

    }
}
