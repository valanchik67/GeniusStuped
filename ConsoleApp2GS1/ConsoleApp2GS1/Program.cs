using System;
using System.IO;

namespace ConsoleApp2GS1
{
    internal class Program
    {
        const string QuestionsFile = "questions.txt";
        const string ResultsFile = "results.txt";
        static void Main(string[] args)
        {
            string[] questions = { "Сколько будет 2 + 2 * 2?", "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?", "На двух руках 10 пальцев. Сколько пальцев на 5 руках?", "Укол делают каждые полчаса. Сколько нужно минут для трех уколов?", "5 свечей горело, две потухли. Сколько свечей осталось?" };
            int[] answers = { 6, 9, 25, 60, 2 };
            if (File.Exists(QuestionsFile))
            {
                string[] lines;
                try
                {
                    lines = File.ReadAllLines(QuestionsFile);
                }
                catch (IOException)
                {
                    Console.WriteLine("Не удалось прочитать questions.txt.");
                    return;
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("Нет доступа к questions.txt.");
                    return;
                }
                if (lines.Length % 2 != 0)
                {
                    Console.WriteLine("У одного из вопросов нет ответа");
                    return;
                }
                questions = new string[lines.Length / 2];
                answers = new int[questions.Length];
                for (int i = 0;i < questions.Length;i++)
                {
                    questions[i] = lines[i*2];
                    if (!int.TryParse(lines[i*2+1],out answers[i]))
                    {
                        Console.WriteLine("В файле найден ответ, который не является числом");
                        return;
                }
                }
            }
            Console.WriteLine("Введите ваше ФИО:");
            string name = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(name) || name.Contains(";"))
            {
                Console.WriteLine("Введите непустое ФИО без символа ';':");
                var input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }
                name = input;
            }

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
                    var question = Console.ReadLine();
                    while(questions != string.IsNullOrWhiteSpace(question))
                    {
                        Console.WriteLine("Вопрос не может быть пустой строчкой.");
                        question = Console.ReadLine();
                    }
                    if (question == null)
                    {
                        return;
                    }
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
                    if (SaveQuestions(newQueations,newAnswers))
                    {
                        questions = newQueations;
                        answers = newAnswers;
                        Console.WriteLine("Вопрос успешно добавлен!");
                    }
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
                            if (SaveQuestions(newQueations,newAnswers))
                            {
                                questions = newQueations;
                                answers = newAnswers;
                                Console.WriteLine("Вопроc успешно удален!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Неверный номер");
                        }
                    }
                }
                else if (action == 3)
                {
                    if (questions.Length == 0)
                    {
                        Console.WriteLine("Добавь хотя бы один вопрос!");
                    }
                    else
                    {
                        choice = "нет";
                    }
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
        static bool SaveQuestions(string[] questions, int[] answers)
        {
            string[] lines = new string[questions.Length * 2];
            for(int i = 0;i < questions.Length;i++)
            {
                lines[i*2] = questions[i];
                lines[i*2+1] = answers[i].ToString();
            }
            string tempFile = "questions-" + Path.GetRandomFileName();
            try
            {
                File.WriteAllLines(tempFile,lines);
                File.Move(tempFile,QuestionsFile, true);
                return true;
            }
            catch (IOException)
            {
                Console.WriteLine("Не удалось сохранить вопросы.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Нет доступа для записи вопросов.");
                return false;
            }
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
                if (parts.Length == 3)
                {
                    Console.WriteLine(parts[0].PadRight(20) + parts[1].PadRight(25) + parts[2]);
                }
            }
        }
        static string UserAnswer()
        {
            Console.WriteLine();
            Console.WriteLine("Хочешь пройти тест еще раз?)))");
            Console.WriteLine();
            Console.WriteLine("Введите да или нет");
            Console.WriteLine();
            string repeat = Console.ReadLine() ?? "нет";
            while (repeat != "да" && repeat != "нет")
            {
                Console.WriteLine("Пожалуйста, введите да или нет");
                repeat = Console.ReadLine() ?? "нет";
            }
            return repeat;
        }
    }
}

