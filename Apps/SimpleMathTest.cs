using System;
using System.Collections.Generic;
using System.Text;

using static WholeProjectFucntions.InputManager;
using static WholeProjectFunctions.Functions;
using static System.Console;

namespace MainProject_frm2.Apps
{
    internal class SimpleMathTest
    {
        /// <summary>
        /// Главная логика класса
        /// </summary>
        public static void MainLogic()
        {
            short QuestionNum = 1;
            short counter = 0;
            const short MAX_QUESTIONS = 3;

            do
            {
                string text = "";
                string anExpression = "";
                short operation = -1, res = -1;
                short a = -1, b = -1;

                //get a random expression
                a = GenerateRandomNum(0, 100 + 1);
                b = GenerateRandomNum(0, 100 + 1);
                operation = GenerateRandomNum(0, 3);

                res = CalculateAnExpression(a, b, operation);
                anExpression = BuildALine(a, b, operation);
                text = $"Вопрос №{QuestionNum}\\{MAX_QUESTIONS}\nПосчитайте: {anExpression}";

                if (checkTheAnswer(res, text))
                {
                    counter++;
                }
                Pause();
                Clear();

                QuestionNum += 1;

                Clear();
            } while (QuestionNum <= MAX_QUESTIONS);


            WriteLine($"Вы ответили правильно на {counter}\\{MAX_QUESTIONS} вопросов.");
            Pause();
        }
        /// <summary>
        /// получить и проверить ответ пользователя
        /// </summary>
        /// <param name="res">Правильный ответ</param>
        /// <param name="text">Тект, который будет печататься при неверном вводе</param>
        /// <returns></returns>
        internal static bool checkTheAnswer(short res, string text)
        {
            short usersAnswer = InputNum<short>(short.TryParse, text);

            if (res == usersAnswer)
            {

                Paint("Ответ правильный! Переходим дальше. . .", ConsoleColor.Green);
                return true;
            }
            else
            {
                Paint("Ответ неверный! Переходим дальше. . .", ConsoleColor.Yellow);
                return false;
            }
        }
        /// <summary>
        /// Посчитать выражение с заданными параметрами и оператором
        /// </summary>
        /// <param name="a">Первый параметр</param>
        /// <param name="b">Второй параметр</param>
        /// <param name="opr">Арифметический оператор</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        internal static short CalculateAnExpression(short a, short b, short opr)
        {
            switch (opr)
            {
                case 0: // +
                    {
                        return (short)(a + b);
                    }
                case 1: // -
                    {
                        return (short)(a - b);
                    }
                case 2: // *
                    {
                        return (short)(a * b);
                    }
            }
            throw new Exception("Был передан неверный оператор");
        }

        /// <summary>
        /// Получить случайное число в диапазоне от start до end, не включая end
        /// </summary>
        /// <param name="start">Начало диапазона</param>
        /// <param name="end">Конец диапазанадиапозона</param>
        /// <returns>Случайное число в указанном диапазоне</returns>
        internal static short GenerateRandomNum(int start, int end)
        {
            Random rand = new();
            return (short)rand.Next(start, end);
        }
        /// <summary>
        /// Построить строку выражения для отображения
        /// </summary>
        /// <param name="a">Первый параметр выражения</param>
        /// <param name="b">Второй параметр выражения</param>
        /// <param name="opr">Арефмитический оператор</param>
        /// <returns>Выражение в виде строки</returns>
        internal static string BuildALine(short a, short b, short opr)
        {
            string line = "";
            switch (opr)
            {
                case 0:
                    {
                        line = "+";
                        break;
                    }
                case 1:
                    {
                        line = "-";
                        break;
                    }
                case 2:
                    {
                        line = "*";
                        break;
                    }
            }

            line = $"{a} {line} {b}";
            return line;
        }
    }
}
