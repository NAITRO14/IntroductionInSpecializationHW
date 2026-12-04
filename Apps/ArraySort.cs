using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static System.Console;
using static WholeProjectFunctions.Functions;
using static WholeProjectFucntions.InputManager;

namespace MainProject_frm2.Apps
{
    /// <summary>
    /// Функционал кейса сортировок
    /// </summary>
    internal class ArraySort
    {
        /// <summary>
        /// Сгруппированнные в программу методы класса
        /// </summary>
        public static void MainLogic()
        {
            Random r = new Random();

            ArrayInterface basicArray = new ArrayInterface(GetAnArray(InputArraysLength(), x => x));
            ArrayInterface basicCopy = basicArray.GetCopy();

            Clear();
            Write("Исходный массив: "); basicArray.Print();
            WriteLine("====================");

            //ar1
            WriteLine("Gnome sort");

            ArrayInterface sortedAr1 = basicArray.GetCopy();
            sortedAr1.GnomeSort();

            
            Write("Результат: "); sortedAr1.Print();
            WriteLine($"Время выполнения: {Tests.CheckTime(basicArray, basicArray.GnomeSort)}");
            WriteLine("====================");
            //====


            //ar2
            WriteLine("Cocktail sort");

            ArrayInterface sortedAr2 = basicArray.GetCopy();
            sortedAr2.CocktailSort();

            Write("Результат: "); sortedAr2.Print();
            WriteLine($"Время выполнения: {Tests.CheckTime(basicCopy, basicArray.CocktailSort)}");
            WriteLine("====================");

            //====

            Pause();
        }
        /// <summary>
        /// Получить массив с заданной длинной, заполенный рандомными значениями
        /// </summary>
        /// <typeparam name="T">Тип массива</typeparam>
        /// <param name="Length">Длинна массива</param>
        /// <param name="convert">Функция для определения типа массива( (х) => x )</param>
        /// <returns>Массив типа Т, заполненный случайными значениями от 1 до 100(включая)</returns>
        public static T[] GetAnArray<T>(int Length, Func<int, T> convert) where T : struct
        {
            T[] ar = new T[Length];
            Random r = new Random();

            for (short i = 0; i < ar.Length; i++)
            {
                ar[i] = convert(r.Next(1, 100 + 1)); // !!!
            }

            return ar;
        }
        /// <summary>
        /// Ввести длинну массива
        /// </summary>
        /// <returns>Целое число типа int</returns>
        public static int InputArraysLength()
        {
            int len = InputNum<int>(int.TryParse, "Введите длинну массива", 0);

            return len;
        }
    }
    internal class Tests
    {
        /// <summary>
        /// Проверить сортировку, использовав ее 10 раз и взяв среднее время сортировки
        /// </summary>
        /// <param name="ar">Сортируемый массив</param>
        /// <param name="del">Сортировка</param>
        /// <returns></returns>
        public static double CheckTime(ArrayInterface ar, Action del)
        {
            const int ATTEMPTS = 10;

            double[] measurements = new double[ATTEMPTS];


            for (int i = 0; i < ATTEMPTS; i++)
            {
                var sw = Stopwatch.StartNew();
                del();
                sw.Stop();
                measurements[i] = sw.Elapsed.TotalMilliseconds;
            }

            double res = 0;

            for (int i = 0; i < measurements.Length; i++)
            {
                res += measurements[i];
            }

            return Math.Round(res / measurements.Length, 5);
        }
    }
}
