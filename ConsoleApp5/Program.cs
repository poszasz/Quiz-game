using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizGame
{
    class Program
    {
        private static int numberOfQuestions = 5; // Default value

        static void Main(string[] args)
        {
            ShowMainMenu();
        }

        static void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== KVIZ JÁTÉK ===");
                Console.WriteLine("1. Játék indítása");
                Console.WriteLine("2. Beállítások");
                Console.WriteLine("3. Kilépés");
                Console.Write("\nVálassz egy menüpontot (1-3): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StartGame();
                        break;
                    case "2":
                        ShowSettings();
                        break;
                    case "3":
                        Console.WriteLine("\nKöszönöm, hogy játszottál! Viszlát!");
                        return;
                    default:
                        Console.WriteLine("Érvénytelen választás! Nyomj egy billentyűt a folytatáshoz...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowSettings()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== BEÁLLÍTÁSOK ===");
                Console.WriteLine($"Jelenlegi kérdések száma: {numberOfQuestions}");
                Console.WriteLine("\nVálassz a következő opciók közül:");
                Console.WriteLine("1. 5 kérdés");
                Console.WriteLine("2. 10 kérdés");
                Console.WriteLine("3. 20 kérdés");
                Console.WriteLine("4. Vissza a főmenübe");
                Console.Write("\nVálassz (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        numberOfQuestions = 5;
                        Console.WriteLine($"\nBeállítva: {numberOfQuestions} kérdés");
                        break;
                    case "2":
                        numberOfQuestions = 10;
                        Console.WriteLine($"\nBeállítva: {numberOfQuestions} kérdés");
                        break;
                    case "3":
                        numberOfQuestions = 20;
                        Console.WriteLine($"\nBeállítva: {numberOfQuestions} kérdés");
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Érvénytelen választás!");
                        break;
                }

                Console.WriteLine("Nyomj egy billentyűt a folytatáshoz...");
                Console.ReadKey();
            }
        }

        static void StartGame()
        {
            // Create question list with answers (true = I, false = H)
            List<Question> questions = CreateQuestions();

            // Check if we have enough questions
            if (questions.Count < numberOfQuestions)
            {
                Console.WriteLine($"Hiba: Nincs elég kérdés a listában! ({questions.Count}/{numberOfQuestions})");
                Console.WriteLine("Nyomj egy billentyűt a visszalépéshez...");
                Console.ReadKey();
                return;
            }

            // Randomly select the specified number of unique questions
            Random random = new Random();
            List<Question> selectedQuestions = questions.OrderBy(q => random.Next()).Take(numberOfQuestions).ToList();

            int score = 0;
            int questionNumber = 1;

            Console.Clear();
            Console.WriteLine("=== JÁTÉK INDUL ===");
            Console.WriteLine($"Kérdések száma: {numberOfQuestions}");
            Console.WriteLine("Válaszolj 'I'-re (Igaz) vagy 'H'-ra (Hamis) a kérdésekre.\n");
            Console.WriteLine("Nyomj egy billentyűt a játék kezdéséhez...");
            Console.ReadKey();

            // Ask each question
            foreach (var question in selectedQuestions)
            {
                Console.Clear();
                Console.WriteLine($"Kérdés {questionNumber}/{numberOfQuestions}:");
                Console.WriteLine($"\n{question.Text}");
                Console.Write("\nVálaszod (I/H): ");

                string input = Console.ReadLine()?.ToUpper().Trim();

                // Validate input
                while (input != "I" && input != "H")
                {
                    Console.Write("Érvénytelen válasz! Kérlek használd az 'I'-t (Igaz) vagy 'H'-t (Hamis): ");
                    input = Console.ReadLine()?.ToUpper().Trim();
                }

                bool userAnswer = input == "I";

                // Check answer
                if (userAnswer == question.Answer)
                {
                    Console.WriteLine("\n✅ Helyes!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"\n❌ Nem helyes! A helyes válasz: {(question.Answer ? "I" : "H")}");
                }

                Console.WriteLine($"\nJelenlegi pontszám: {score}/{questionNumber}");
                Console.WriteLine("Nyomj egy billentyűt a következő kérdéshez...");
                Console.ReadKey();
                questionNumber++;
            }

            // Display final results
            Console.Clear();
            Console.WriteLine("=== JÁTÉK VÉGE ===");
            Console.WriteLine($"\nVégeredmény: {score}/{numberOfQuestions}");
            double percentage = (double)score / numberOfQuestions * 100;
            Console.WriteLine($"Sikerráta: {percentage:F1}%");

            // Rating based on score
            string rating = GetRating(score, numberOfQuestions);
            Console.WriteLine($"\n{rating}");

            Console.WriteLine("\nNyomj egy billentyűt a visszalépéshez a főmenübe...");
            Console.ReadKey();
        }

        static List<Question> CreateQuestions()
        {
            return new List<Question>
            {
                new Question("A Föld a Naprendszer legnagyobb bolygója.", false),
                new Question("A párizsi Eiffel-tornyot 1889-ben adták át.", true),
                new Question("A víz forráspontja 100 Celsiusz-fokon van.", true),
                new Question("William Shakespeare születésnapja április 23-án van.", true),
                new Question("A krokodilok könnyeket sírnak, amikor zsákmányt esznek.", true),
                new Question("Az Amazonas a leghosszabb folyó a világon.", true),
                new Question("A Hold mesterséges műhold.", false),
                new Question("A csoki mérgező a kutyák számára.", true),
                new Question("A Python egy programozási nyelv.", true),
                new Question("A Sahara a legnagyobb sivatag a világon.", true),
                new Question("A szivárvány 7 színből áll.", true),
                new Question("A Titanic hajó sosem süllyedt el.", false),
                new Question("A banán fa termése.", false),
                new Question("A Földön 6 kontinens van.", false),
                new Question("A Minecraftot a Microsoft fejlesztette.", false),
                new Question("A Föld légköre főleg nitrogénből áll.", true),
                new Question("A szamurájak az ókori Rómából származnak.", false),
                new Question("A human testnek 206 csontja van.", true),
                new Question("A Föld a Nap körül kering.", true),
                new Question("A szén atomjai 6 protonból állnak.", true),
                new Question("A Mars a Naprendszer legmelegebb bolygója.", false),
                new Question("A Leonardo da Vinci festette a Mona Lisát.", true),
                new Question("A hang gyorsabban terjed vízben, mint levegőben.", true),
                new Question("A Sydney Ausztrília fővárosa.", false),
                new Question("A kávé növény termése a bab.", true)
            };
        }

        static string GetRating(int score, int totalQuestions)
        {
            double percentage = (double)score / totalQuestions * 100;

            if (percentage >= 90) return "🏆 Kiváló! Zseniális teljesítmény!";
            if (percentage >= 80) return "🌟 Nagyon jó! Kiváló tudás!";
            if (percentage >= 70) return "👍 Jó! Szép eredmény!";
            if (percentage >= 60) return "🔶 Átlagos! Megfelelt.";
            if (percentage >= 50) return "⚠️  Elégtelen! Gyakorolj még!";
            return "❌ Szükséged van több gyakorlásra!";
        }
    }

    class Question
    {
        public string Text { get; set; }
        public bool Answer { get; set; }

        public Question(string text, bool answer)
        {
            Text = text;
            Answer = answer;
        }
    }
}