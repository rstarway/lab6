using System.Text;

namespace ConsoleApp
{
    /// <summary>
    /// Точка входа в программу учёта сотрудников.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает главное меню.
        /// </summary>
        private static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Menu menu = new Menu(Console.In, Console.Out);
            menu.Run();
        }
    }
}
