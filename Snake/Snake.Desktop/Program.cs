using System;
using Microsoft.Xna.Framework;

namespace Snake
{
    /// <summary>
    /// The main class.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            using (Game game = new PlatformSnakeGame())
                game.Run();
        }
    }
}