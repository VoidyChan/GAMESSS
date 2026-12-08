using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMESSS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МИНИ-ИГРЫ НА C# ===");
                Console.WriteLine("1 - Викторина");
                Console.WriteLine("2 - Виселица");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбери игру: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    PlayQuiz();
                }
                else if (choice == "2")
                {
                    PlayHangman();
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }

        static void PlayQuiz()
        {
            Console.Clear();
            Console.WriteLine("=== ВИКТОРИНА ===");
            Console.WriteLine("Правила: отвечай на вопросы, вводя цифру от 1 до 4.");
            Console.WriteLine("Нажми Enter, чтобы начать...");
            Console.ReadLine();

            string[] questions = {
                "Какой язык программирования мы изучаем?",
                "Сколько бит в одном байте?",
                "Столица Франции?",
                "Как называется главный метод в C#-программе?",
                "Что выведет Console.WriteLine(2 + 2)?"
            };

            string[,] options = {
                { "1) Python", "2) C#", "3) Java", "4) C++" },
                { "1) 4", "2) 8", "3) 16", "4) 32" },
                { "1) Берлин", "2) Рим", "3) Париж", "4) Мадрид" },
                { "1) Start", "2) Begin", "3) Main", "4) Run" },
                { "1) 4", "2) 22", "3) Ошибку", "4) 44" }
            };

            int[] correct = { 2, 2, 3, 3, 1 };

            int score = 0;
            int total = questions.Length;

            for (int i = 0; i < total; i++)
            {
                Console.Clear();
                Console.WriteLine($"Вопрос {i + 1} из {total}:");
                Console.WriteLine(questions[i]);
                Console.WriteLine();

                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine(options[i, j]);
                }

                int answer = 0;
                bool isValid = false;

                do
                {
                    Console.Write("\nВаш ответ (1-4): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out answer) && answer >= 1 && answer <= 4)
                    {
                        isValid = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите число от 1 до 4.");
                    }
                } while (!isValid);

                if (answer == correct[i])
                {
                    Console.WriteLine("Верно!");
                    score++;
                }
                else
                {
                    int rightIndex = correct[i] - 1;
                    Console.WriteLine($"Неверно, правильный ответ: {options[i, rightIndex]}");
                }

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
            }

            Console.Clear();
            double percent = (double)score / total * 100;
            string title = "";

            if (percent < 40)
                title = "Новичок";
            else if (percent < 70)
                title = "Знаток";
            else if (percent < 90)
                title = "Мастер";
            else
                title = "Гений";

            Console.WriteLine("=== ИТОГИ ВИКТОРИНЫ ===");
            Console.WriteLine($"Правильных ответов: {score} из {total} ({percent:F0}%)");
            Console.WriteLine($"Ваш титул: {title}");
            Console.WriteLine("\nНажмите Enter, чтобы вернуться в меню...");
            Console.ReadLine();
        }

        static void PlayHangman()
        {
            string[] words = {
                "ПРОГРАММА", "МАССИВ", "ПЕРЕМЕННАЯ", "КОМПЬЮТЕР",
                "АЛГОРИТМ", "КОНСОЛЬ", "ФУНКЦИЯ", "СТРОКА"
            };

            string[] gallows = {
                "",
                "",
                "  +---+\n  |   |\n      |\n      |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n      |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n  |   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n /    |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n / \\  |\n      |\n========="
            };

            Random rnd = new Random();
            string secretWord = words[rnd.Next(words.Length)];

            char[] guessed = new char[secretWord.Length];
            for (int i = 0; i < guessed.Length; i++)
            {
                guessed[i] = '_';
            }

            int errors = 0;
            int maxErrors = 6;
            string usedLetters = "";
            string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

            while (errors < maxErrors && new string(guessed) != secretWord)
            {
                Console.Clear();
                Console.WriteLine("=== ВИСЕЛИЦА ===");

                int artIndex = errors == 0 ? 0 : errors + 2;
                Console.WriteLine(gallows[artIndex]);

                Console.Write("\nСлово: ");
                for (int i = 0; i < guessed.Length; i++)
                {
                    Console.Write(guessed[i] + " ");
                }

                Console.WriteLine($"\n\nИспользованные буквы: {usedLetters}");
                Console.WriteLine($"Ошибок: {errors} из {maxErrors} (осталось попыток: {maxErrors - errors})");

                char letter = ' ';
                bool validInput = false;

                while (!validInput)
                {
                    Console.Write("\nВведите русскую букву: ");
                    string input = Console.ReadLine();

                    if (string.IsNullOrEmpty(input) || input.Length != 1)
                    {
                        Console.WriteLine("Ошибка! Введите ровно одну букву.");
                        continue;
                    }

                    letter = char.ToUpper(input[0]);

                    if (!alphabet.Contains(letter))
                    {
                        Console.WriteLine("Ошибка! Это не русская буква.");
                        continue;
                    }

                    if (usedLetters.Contains(letter))
                    {
                        Console.WriteLine("Эта буква уже была!");
                        continue;
                    }

                    validInput = true;
                }

                usedLetters += letter + " ";

                bool found = false;
                for (int i = 0; i < secretWord.Length; i++)
                {
                    if (secretWord[i] == letter)
                    {
                        guessed[i] = letter;
                        found = true;
                    }
                }

                if (!found)
                {
                    errors++;
                }
            }

            Console.Clear();
            Console.WriteLine("=== ИТОГ ИГРЫ ===");
            int finalArt = errors == 0 ? 0 : errors + 2;
            Console.WriteLine(gallows[finalArt]);

            if (new string(guessed) == secretWord)
            {
                Console.WriteLine($"\nПобеда! Загаданное слово: {secretWord}");
            }
            else
            {
                Console.WriteLine($"\nПроигрыш! Загаданное слово: {secretWord}");
            }

            Console.WriteLine("\nНажмите Enter, чтобы вернуться в меню...");
            Console.ReadLine();

        }
    }
}
