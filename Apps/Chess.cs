using System;
using System.Collections.Generic;
using System.Text;

using Chess;

namespace MainProject_frm2.Apps
{
    /// <summary>
    /// Класс, вызывающий логику шахмат
    /// </summary>
    internal class ChessG
    {
        /// <summary>
        /// Вызов игры из проекта Chess
        /// </summary>
        /// <param name="args">Параметры для Main</param>
        public static void StartGameChess(string[] args)
        {
            Chess.Program.Main(args);
        }
    }
}
