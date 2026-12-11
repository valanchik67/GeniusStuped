using System;
using System.IO;

namespace ConsoleApp2GS1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ваше фио:");
            Console.WriteLine();
            string name = Console.ReadLine();
            Console.WriteLine();
            string[] questions = { "Сколько будет 2 + 2 * 2?", "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?", "На двух руках 10 пальцев. Сколько пальцев на 5 руках?", "Укол делают каждые полчаса. Сколько нужно минут для трех уколов?", "5 свечей горело, две потухли. Сколько свечей осталось?" };
            int[] answers = { 6, 9, 25, 60, 2 };
            string choice = "да";
            while (choice == "да")
            {
                Console.WriteLine();
                Console.WriteLine("1. Добавить вопрос");
                Console.WriteLine("2. Удалить вопрос");
                Console.WriteLine("3. Завершить редактирование");
                Console.WriteLine("Выберите действие:");
                int action;
                while (!int.TryParse(Console.ReadLine(), out action))
                {
                    Console.WriteLine("Введите число");
                }
                if (action == 1 || action == 2)
                {
                    Console.WriteLine();
                    if (questions.Length == 0)
                    {
                        Console.WriteLine("Вопросов нет");
                    }
                    else
                    {
                        Console.WriteLine("Список вопросов:");
                        for (int i = 0; i < questions.Length; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + questions[i]);
                        }

                    }
                    Console.WriteLine();
                }
                if (action == 1)
                {
                    Console.WriteLine("Введите вопрос:");
                    string question = Console.ReadLine();
                    Console.WriteLine("Введите правильный ответ");
                    int answer;
                    while (!int.TryParse(Console.ReadLine(), out answer))
                    {
                        Console.WriteLine("Введите число");
                    }
                    string[] newQueations = new string[questions.Length + 1];
                    int[] newAnswers = new int[answers.Length + 1];
                    for (int i = 0; i < questions.Length; i++)
                    {
                        newQueations[i] = questions[i];
                        newAnswers[i] = answers[i];
                    }
                    newQueations[questions.Length] = question;
                    newAnswers[answers.Length] = answer;
                    questions = newQueations;
                    answers = newAnswers;
                    Console.WriteLine("Вопрос успешно добавлен!");
                }
                else if (action == 2)
                {
                    if (questions.Length > 0)
                    {
                        Console.WriteLine("Введите номер вопроса для удаления:");
                        int number;
                        while (!int.TryParse(Console.ReadLine(), out number))
                        {
                            Console.WriteLine("Введите число");
                        }
                        if (number >= 1 && number <= questions.Length)
                        {
                            string[] newQueations = new string[questions.Length - 1];
                            int[] newAnswers = new int[questions.Length - 1];
                            int j = 0;
                            for (int i = 0; i < questions.Length; i++)
                            {
                                if (i != number - 1)
                                {
                                    newQueations[j] = questions[i];
                                    newAnswers[j] = answers[i];
                                    j++;
                                }
                            }
                            questions = newQueations;
                            answers = newAnswers;
                            Console.WriteLine("Вопроc успешно удален!");
                        }
                        else
                        {
                            Console.WriteLine("Неверный номер");
                        }
                    }
                }
                else if (action == 3)
                {
                    choice = "нет";
                }
                else
                {
                    Console.WriteLine("Неверное действие");
                }
            }

            string repeat = "да";
            while (repeat == "да")
            {
                int correctAnswersCount = PlayQuiz(questions, answers);
                Console.WriteLine();
                int procent = correctAnswersCount * 100 / questions.Length;
                string diagnosis = UserDiagnosis(procent);
                Console.WriteLine(name + " набрал: " + correctAnswersCount + " правильных ответов");
                Console.WriteLine("Процент правильных ответов: " + procent + "%");
                Console.WriteLine(name + ", ваш диагноз: " + diagnosis);
                Console.WriteLine();
                File.AppendAllText("results.txt", name + ";" + correctAnswersCount + ";" + diagnosis + Environment.NewLine);
                Console.WriteLine();
                Console.WriteLine("Результат сохранен");
                Console.WriteLine();
                ShowResults();
                repeat = UserAnswer();
            }
            Console.WriteLine("Спасибо за прохождение нашего теста!)");

        }
        static int PlayQuiz(string[] questions, int[] answers)
        {
            int correctAnswersCount = 0;
            int[] num = new int[questions.Length];
            for (int i = 0; i < num.Length; i++)
            {
                num[i] = i;
            }
            Random random = new Random();
            for (int i = 0; i < num.Length; i++)
            {
                int k = random.Next(i, num.Length);
                int mixing = num[i];
                num[i] = num[k];
                num[k] = mixing;
            }
            for (int i = 0; i < questions.Length; i++)
            {
                int index = num[i];
                Console.WriteLine(questions[index]);
                int userAnswer;
                while (!int.TryParse(Console.ReadLine(), out userAnswer))
                {
                    Console.WriteLine("Пожалуйста, введите число");
                }
                if (userAnswer == answers[index])
                {
                    Console.WriteLine();
                    Console.WriteLine("Правильно!!!");
                    Console.WriteLine();
                    correctAnswersCount++;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Неправильно((");
                    Console.WriteLine();
                }
            }
            return correctAnswersCount;
        }
        static string UserDiagnosis(int procent)
        {
            if (procent == 100)
            {
                return "ГЕНИЙ";
            }
            else if (procent >= 80)
            {
                return "ТАЛАНТ";
            }
            else if (procent >= 60)
            {
                return "НОРМАЛЬНЫЙ";
            }
            else if (procent >= 40)
            {
                return "ДУРАК";
            }
            else if (procent >= 20)
            {
                return "КРЕТИН";
            }
            else
            {
                return "ИДИОТ";
            }
        }
        static void ShowResults()
        {
            Console.WriteLine();
            Console.WriteLine("Все результаты");
            Console.WriteLine("ФИО".PadRight(20) + "Правильных ответов".PadRight(25) + "Диагноз");
            Console.WriteLine("-----------------------------------------------------");
            string[] res = File.ReadAllLines("results.txt");
            foreach (string result in res)
            {
                string[] parts = result.Split(';');
                Console.WriteLine(parts[0].PadRight(20) +


parts[1].PadRight(25) + parts[2]);
            }
        }
        static string UserAnswer()
        {
            Console.WriteLine();
            Console.WriteLine("Хочешь пройти тест еще раз?)))");
            Console.WriteLine();
            Console.WriteLine("Введите да или нет");
            Console.WriteLine();
            string repeat = Console.ReadLine();
            while (repeat != "да" && repeat != "нет")
            {
                Console.WriteLine("Пожалуйста, введите да или нет");
                repeat = Console.ReadLine();
            }
            return repeat;
        }
    }
}

