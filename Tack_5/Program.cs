

namespace Tack5_ExaminationSystem
{
    enum Level { Easy, Medium, Hard }

    
    abstract class Question
    {
        public string Header { get; set; } = "";
        public int Marks { get; set; }
        public Level Level { get; set; }

       
        public virtual void AddQuestionData()
        {
            Console.Write("Header: "); Header = Console.ReadLine() ?? "";
            Console.Write("Marks: "); int.TryParse(Console.ReadLine(), out int marks); Marks = marks;
            Console.Write("Level (Easy, Medium, Hard): ");
            if (!Enum.TryParse(Console.ReadLine(), true, out Level lvl)) lvl = Level.Easy;
            Level = lvl;
        }

        public abstract void Display();
        public abstract bool CheckAnswer();
    }

    
    class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public override void AddQuestionData()
        {
            base.AddQuestionData(); 
            Console.Write("Correct Answer (true/false): ");
            bool.TryParse(Console.ReadLine(), out bool ans);
            CorrectAnswer = ans;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header}\n1- True\n2- False");
        }

        public override bool CheckAnswer()
        {
            if (int.TryParse(Console.ReadLine(), out int answer))
            {
                return (answer == 1 && CorrectAnswer) || (answer == 2 && !CorrectAnswer);
            }
            return false;
        }
    }

    class ChooseOneQuestion : Question
    {
        public List<string> Choices { get; set; } = [];
        public int CorrectChoice { get; set; }

        public override void AddQuestionData()
        {
            base.AddQuestionData();
            for (int j = 0; j < 4; j++)
            {
                Console.Write($"Choice {j + 1}: ");
                Choices.Add(Console.ReadLine() ?? "");
            }
            Console.Write("Correct Choice Number: ");
            int.TryParse(Console.ReadLine(), out int correct);
            CorrectChoice = correct;
        }

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Count; i++) Console.WriteLine($"{i + 1}- {Choices[i]}");
        }

        public override bool CheckAnswer() =>
            int.TryParse(Console.ReadLine(), out int answer) && answer == CorrectChoice;
    }

   
    class MultipleChoiceQuestion : Question
    {
        public List<string> Choices { get; set; } = [];
        public string CorrectAnswers { get; set; } = "";

        public override void AddQuestionData()
        {
            base.AddQuestionData();
            for (int j = 0; j < 4; j++)
            {
                Console.Write($"Choice {j + 1}: ");
                Choices.Add(Console.ReadLine() ?? "");
            }
            Console.Write("Correct Answers (e.g., 1,3): ");
            CorrectAnswers = Console.ReadLine() ?? "";
        }

        public override void Display()
        {
            Console.WriteLine(Header);
            for (int i = 0; i < Choices.Count; i++) Console.WriteLine($"{i + 1}- {Choices[i]}");
            Console.WriteLine("Enter answers separated by comma (e.g., 1,3):");
        }

        public override bool CheckAnswer() => Console.ReadLine() == CorrectAnswers;
    }

    class Program
    {
        private static readonly List<Question> QuestionBank = [];

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n===== Main Menu =====\n1- Doctor Mode\n2- Student Mode\n3- Exit");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice == 3) break;

                if (choice == 1) DoctorMode();
                else if (choice == 2) StudentMode();
            }
        }

        static void DoctorMode()
        {
            Console.Write("Enter Number Of Questions: ");
            if (!int.TryParse(Console.ReadLine(), out int count)) return;

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("\n1- True/False\n2- Choose One\n3- Multiple Choice");
                if (!int.TryParse(Console.ReadLine(), out int type)) continue;

               
                Question? question = type switch
                {
                    1 => new TrueFalseQuestion(),
                    2 => new ChooseOneQuestion(),
                    3 => new MultipleChoiceQuestion(),
                    _ => null
                };

                if (question != null)
                {
                    question.AddQuestionData(); 
                    QuestionBank.Add(question);
                }
            }
        }

        static void StudentMode()
        {
            Console.WriteLine("1- Practical\n2- Final");
            if (!int.TryParse(Console.ReadLine(), out int examType)) return;

            Console.Write("Choose Level (Easy, Medium, Hard): ");
            if (!Enum.TryParse(Console.ReadLine(), true, out Level level)) return;

            var selectedQuestions = QuestionBank.Where(q => q.Level == level).ToList();
            int count = examType == 1 ? selectedQuestions.Count / 2 : selectedQuestions.Count;

            if (count == 0) { Console.WriteLine("No questions available for this level."); return; }

            int totalMarks = 0, studentMarks = 0;

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("\n----------------------------");
                selectedQuestions[i].Display(); 
                totalMarks += selectedQuestions[i].Marks;

                if (selectedQuestions[i].CheckAnswer()) 
                {
                    studentMarks += selectedQuestions[i].Marks;
                    Console.WriteLine("Correct Answer!");
                }
                else
                {
                    Console.WriteLine("Wrong Answer.");
                }
            }

            Console.WriteLine($"\n===== Your Result = {studentMarks}/{totalMarks} =====");
        }
    }
}