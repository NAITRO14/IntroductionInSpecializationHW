using System.Text;
using WholeProjectFunctions;

using static WholeProjectFunctions.Functions;
using static System.Console;
using MainProject_frm2.Apps;

namespace MainProject_frm2
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            OutputEncoding = Encoding.UTF8;
            List<string> menues = new List<string>()
                {
                    "1|Отгадай ответ",
                    "2|Простой математический тест",
                    "3|Сортировка массива",
                    "4|Игра",
                    "5|Об авторе",
                    "6|Выход",
                };

            bool mainAppLoop = true;
            while (mainAppLoop)
            {
                Clear();
                short mang = (short)(ChooseCase(menues) + 1); // внутри функции нумерация с нуля
                Clear();

                switch (mang)
                {
                    case 1:
                        {
                            CalculateFunction.GameLogic();
                            break;
                        }
                    case 2:
                        {
                            SimpleMathTest.MainLogic();
                            break;
                        }
                    case 3:
                        {
                            ArraySort.MainLogic();
                            break;
                        }
                    case 4:
                        {
                            ChessG.StartGameChess(args);
                            break;
                        }
                    case 5:
                        {
                            AboutAuthor();
                            break;
                        }
                    case 6:
                        {
                            mainAppLoop = QuitLogic();
                            break;
                        }
                    default:
                        {
                            WriteLine("Такого кейса нет. Повторите ввод.");
                            Pause();
                            break;
                        }
                }
            }
            WriteLine("Приложение закрыто пользователем. . .");
        }
        private static void AboutAuthor()
        {
            WriteLine($"Лабораторная работа №2\nПодготовил: {ProjectDataProvider.AuthorsName}\nГруппа: {ProjectDataProvider.AuthorsGroup}");

            WriteLine("            (   )\n" +
                "         (   )  )\n" +
                "          ) (   )\n" +
                "         ( ) (  )\n" +
                "          _) (  )\n" +
                "     .-----------------.\n" +
                "    /                   \\\n" +
                "   |    .-------------._ |\n" +
                "   |   /  ~~~~~~~~~~~~  \\|\n" +
                "   |  |   ( o )  coffee ||\n" +
                "   |  |  ~~~~~~~~~~~~~~ ||\n" +
                "   |   \\_______________/ |\n" +
                "   |                     |\n" +
                "   |     C O F F E E     |\n" +
                "   |_____________________|\n" +
                "   |                     |===\n" +
                "   |                     |===\n" +
                "   |_____________________|\n" +
                "    \\___________________/\n" +
                "       \\_______________/\n" +
                "        ~~~~~~~~~~~~~~~");

            Pause();
        }
        private static bool QuitLogic()
        {
            string? q = "";

            bool ShouldIContinue = true;
            do
            {
                WriteLine("Вы уверены, что хотите выйти из приложения?(Д - Да \\ Н - Нет)");
                Write("Ввод: ");
                q = ReadLine().ToLower();

                //значение возвращается для !bool MainAppLoop!
                if (q == "д")
                {
                    return false;
                }
                else if (q == "н")
                {
                    return true;
                }
                else
                {
                    Clear();
                    WriteLine("Пожалйста, введите один из двух вариантов (Д\\Н)");
                    Pause();
                }
                Clear();

            } while (ShouldIContinue);

            throw new Exception("Ошибка при выходе");

        }
    }
}