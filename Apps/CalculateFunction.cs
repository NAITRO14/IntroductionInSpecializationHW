using System;
using System.Collections.Generic;
using System.Text;

using static WholeProjectFucntions.InputManager;
using static WholeProjectFunctions.Functions;
using static System.Console;

namespace MainProject_frm2.Apps
{
    /// <summary>
    /// Функционал кейса для подсчета функции
    /// </summary>
    internal class CalculateFunction
    {
        /// <summary>
        /// Ввод исходный данных
        /// </summary>
        /// <returns></returns>
        internal static double ToCalculateFuncDialog()
        {
            double a = -1, b = -1;

            a = InputNum<double>(double.TryParse, "Введите число а.");

            b = InputNum<double>(double.TryParse, "Введите число b.");

            return ToCalculateFunc(a, b);
        }

        /// <summary>
        /// Получить значение функции при заданных a и b
        /// </summary>
        /// <param name="a">Первый параметр</param>
        /// <param name="b">Второй параметр</param>
        /// <returns></returns>
        /// <exception cref="DivideByZeroException"></exception>
        /// <exception cref="FormatException"></exception>
        internal static double ToCalculateFunc(double a, double b)
        {
            double numerator = Math.Pow(Math.Sin(a), 3) - Math.Pow(Math.Cos(b), 2);

            if (numerator == 0d)
            {
                throw new DivideByZeroException("Числитель оказался равным нулю");
            }

            double prevRes = (Math.Pow(Math.Sin(a), 2) + Math.Pow(Math.Cos(b), 3)) / numerator;
            if (prevRes < 0)
            {
                throw new FormatException($"Подкоренное выражение оказалось отрицательным: {Math.Round(prevRes, 2)}");
            }

            double res = Math.Sqrt(prevRes);
            return res;
        }

        /// <summary>
        /// Получить ответ пользователя на задачу
        /// </summary>
        /// <param name="correctAnser">Верный ответ на задачу</param>
        internal static void GetUsersAnser(double correctAnser)
        {
            const int MAX_ATTEMTPS = 3;
            //========================

            bool isGameOver = false;
            bool DidUserWin = false;

            double UsersRes = -1;
            int curAttempt = MAX_ATTEMTPS;

            do
            {
                Clear();
                Paint($"Ответ: {correctAnser}", ConsoleColor.Yellow);
                UsersRes = InputNum<double>(double.TryParse, "Найте решение для функции -> f(a, b) = √( (sin²(a) + cos³(b)) \\ (sin³(a) + cos²(b)) )\n" +
                    "Введите свой ответ для задачи(2 знака после зпт.)");


                if (correctAnser == Math.Round(UsersRes, 2))
                {
                    isGameOver = true; //Текст в функции
                    DidUserWin = true;
                }
                else
                {
                    curAttempt--;
                    Paint($"Неверно! У вас осталось {curAttempt}\\{MAX_ATTEMTPS} попыток", ConsoleColor.Yellow);
                    Pause();
                }

                if (curAttempt <= 0) isGameOver = true;
            } while (!isGameOver);

            Clear();
            if (DidUserWin)
            {
                Paint("Вы правильно нашли значение фунции!", ConsoleColor.Green);
            }
            else
            {
                Paint($"К сожалению, вы не справились с решением задачи, правильный ответ был: {correctAnser}.\nВ последний раз вы ответили: {UsersRes}", ConsoleColor.DarkYellow);
            }
            Pause();
        }

        /// <summary>
        /// Главная логика программы
        /// </summary>
        public static void GameLogic()
        {
            double res = -1;

            //ввести знаечния и посчитать функцию(для программы)
            bool TryLoop = true;
            while (TryLoop)
            {
                try
                {
                    res = ToCalculateFuncDialog();
                    TryLoop = false;
                }
                catch (DivideByZeroException e)
                {
                    Paint(e.Message, ConsoleColor.Yellow);
                    Paint("Пожалуйста, укажите другие значения a и b", ConsoleColor.Yellow);
                    Pause();
                    Clear();
                }
                catch (FormatException e)
                {
                    Paint(e.Message, ConsoleColor.Yellow);
                    Paint("Пожалуйста, укажите другие значения a и b", ConsoleColor.Yellow);
                    Pause();
                    Clear();
                }
            }

            res = Math.Round(res, 2);
            //=======================
            GetUsersAnser(res);
        }
    }
}
