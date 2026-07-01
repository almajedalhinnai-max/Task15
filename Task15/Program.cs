using System;
namespace Task15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter program ('S' / 'A'): ");
            char type = char.Parse(Console.ReadLine().ToUpper());
            Console.Write("Enter GPA: ");
            double gpa = double.Parse(Console.ReadLine());
            Console.Write("Enter exam score: ");
            double exam = double.Parse(Console.ReadLine());
            Console.Write("Extracurricular achievement? (yes/no): ");
            string extraInput = Console.ReadLine().ToLower();
            bool extra = (extraInput == "yes");
            switch (type)
            {
                case 'S':
                    if (gpa >= 3.0 && exam >= 75)
                    {
                        Console.WriteLine("Decision: Admitted to Science");
                    }
                    else if (extra)
                    {
                        Console.WriteLine("Decision: Conditionally Admitted to Science");
                    }
                    else
                    {
                        Console.WriteLine("Decision: Not Admitted to Science");
                    }
                    break;

                case 'A':
                    if (gpa >= 2.5 && exam >= 60)
                    {
                        Console.WriteLine("Decision: Admitted to Arts");
                    }
                    else if (extra)
                    {
                        Console.WriteLine("Decision: Conditionally Admitted to Arts");
                    }
                    else
                    {
                        Console.WriteLine("Decision: Not Admitted to Arts");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid program type");
                    break;
            }

            Console.ReadKey();
        }
    }
}