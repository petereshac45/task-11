using System;
using System.Collections.Generic;

class Program
{
    public static List<Question> QuestionBank = new List<Question>();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\nChoose User Type:");
            Console.WriteLine("1 - Doctor");
            Console.WriteLine("2 - Student");
            Console.WriteLine("0 - Exit");
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 0 && choice != 1 && choice != 2))
            {
                Console.WriteLine("Please enter 0, 1 or 2 only:");
            }

            if (choice == 0)
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            User user = (choice == 1) ? new Doctor() : new Student();


            user.Start();

            Console.WriteLine("\nReturning to main menu...\n");
        }
    }
}

// ================= Base Class =================
abstract class User
{
    public abstract void Start();
}

// ================= Question Class =================
class Question
{
    public string Text { get; set; }
    public string Type { get; set; }   // MCQ or TF
    public string[] Choices { get; set; }
    public string CorrectAnswer { get; set; }
    public int Degree { get; set; }
}

// ================= Doctor =================
class Doctor : User
{
    public override void Start()
    {
        Console.WriteLine("\nDoctor Mode");
        Console.Write("Enter number of questions: ");

        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Question q = new Question();

            Console.WriteLine($"\nQuestion {i + 1}");
            Console.WriteLine("Choose Question Type:");
            Console.WriteLine("1 - Multiple Choice");
            Console.WriteLine("2 - True / False");

            int typeChoice;
            while (!int.TryParse(Console.ReadLine(), out typeChoice) || (typeChoice != 1 && typeChoice != 2))
            {
                Console.WriteLine("Enter 1 or 2 only:");
            }

            Console.Write("Enter Question Text: ");
            q.Text = Console.ReadLine();

            if (typeChoice == 1)
            {
                q.Type = "MCQ";
                q.Choices = new string[4];

                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"Choice {j + 1}: ");
                    q.Choices[j] = Console.ReadLine();
                }

                Console.Write("Enter Correct Choice Number (1-4): ");
                q.CorrectAnswer = Console.ReadLine();
            }
            else
            {
                q.Type = "TF";
                Console.Write("Enter Correct Answer (true / false): ");
                q.CorrectAnswer = Console.ReadLine().ToLower();
            }

            Console.Write("Enter Question Degree: ");
            q.Degree = int.Parse(Console.ReadLine());

            Program.QuestionBank.Add(q);
        }

        Console.WriteLine("\nQuestions saved successfully.");
    }
}

// ================= Student =================
class Student : User
{
    public override void Start()
    {
        Console.WriteLine("\nStudent Mode");

        if (Program.QuestionBank.Count == 0)
        {
            Console.WriteLine("No exam available.");
            return;
        }

        int totalScore = 0;
        int totalDegree = 0;

        Console.WriteLine("\nExam Started");

        foreach (Question q in Program.QuestionBank)
        {
            Console.WriteLine("\n" + q.Text);

            string answer;

            if (q.Type == "MCQ")
            {
                for (int i = 0; i < q.Choices.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {q.Choices[i]}");
                }

                Console.Write("Your Answer (1-4): ");
                answer = Console.ReadLine();
            }
            else
            {
                Console.Write("Your Answer (true / false): ");
                answer = Console.ReadLine().ToLower();
            }

            totalDegree += q.Degree;

            if (answer == q.CorrectAnswer)
            {
                totalScore += q.Degree;
            }
        }

        Console.WriteLine("\nExam Finished");
        Console.WriteLine($"Your Score: {totalScore} / {totalDegree}");
    }
}
