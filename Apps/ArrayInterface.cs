using System;
using System.Collections.Generic;
using System.Text;

using static System.Console;

namespace MainProject_frm2.Apps
{
    public class ArrayInterface
    {
        int[] _array;
        int[] Array
        {
            set
            {
                _array = value;
            }
            get
            {
                int[] tmp = new int[_array.Length];
                for (int i = 0; i < _array.Length; i++)
                {
                    tmp [i] = _array[i];
                }
                return tmp;
            }
        }

        int Length
        {
            get => _array.Length;
        }

        public ArrayInterface() { _array = new int[10]; WriteLine("Длинна не была передана, был создан массив размером 10"); }
        public ArrayInterface(int[] array) { _array = array; }
        public ArrayInterface(int length) { _array = new int[length]; }


        /// <summary>
        /// Распечатать массив
        /// </summary>
        /// <typeparam name="T">Тип массива</typeparam>
        /// <param name="array">Исходный массив</param>
        public void Print()
        {
            if (_array.Length > 10)
            {
                WriteLine("Длинна массива больше 10-ти, вывести не получается.");
                return;
            }

            for (int i = 0; i < _array.Length - 1; i++)
            {
                Write(_array[i] + " ");
            }
            WriteLine(_array[_array.Length - 1]);
        }
        public ArrayInterface GetCopy()
        {
            int[] tmp = new int[_array.Length];

            return new ArrayInterface(tmp);
        }

        /// <summary>
        /// Гномья сортировка
        /// </summary>
        /// <typeparam name="T">Тип массива</typeparam>
        /// <param name="_array">Исходный массив</param>
        /// <returns>Отсортированаая версия исходного массива</returns>
        public void GnomeSort()
        {
            int i = 0;
            while (i < _array.Length - 1)
            {
                if (_array[i].CompareTo(_array[i + 1]) <= 0)
                {
                    i++;
                }
                else
                {
                    int tmp = _array[i];
                    _array[i] = _array[i + 1];
                    _array[i + 1] = tmp;

                    if (i > 0) i--;
                }
            }

        }

        /// <summary>
        /// Шейк-сортировка
        /// </summary>
        /// <typeparam name="T">Тип массива</typeparam>
        /// <param name="_array">Исходный массив</param>
        /// <returns>Отсортированная версия исходного массива</returns>
        public void CocktailSort()
        {
            int left = 0;
            int right = _array.Length - 1;
            bool swaped = true;

            while (swaped && left < right)
            {
                swaped = false;
                for (int i = left; i < right; i++)
                {
                    if (_array[i].CompareTo(_array[i + 1]) > 0)
                    {
                        int tmp = _array[i];
                        _array[i] = _array[i + 1];
                        _array[i + 1] = tmp;

                        swaped = true;
                    }
                }
                right--;

                for (int i = right; i > left; i--)
                {
                    if (_array[i - 1].CompareTo(_array[i]) > 0)
                    {
                        int tmp = _array[i];
                        _array[i] = _array[i - 1];
                        _array[i - 1] = tmp;

                        swaped = true;
                    }
                }
                left++;
            }
        }

    }
}
