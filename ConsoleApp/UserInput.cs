using System.Globalization;
using Employees;

namespace ConsoleApp
{
    /// <summary>
    /// Читает данные и повторяет запрос только для ошибочного поля.
    /// </summary>
    internal class UserInput
    {
        readonly TextReader reader;
        readonly TextWriter writer;

        /// <summary>
        /// Закончились ли строки во входном потоке.
        /// </summary>
        public bool EndOfInput { get; private set; }

        /// <summary>
        /// Подключает потоки для ввода данных и вывода подсказок.
        /// </summary>
        /// <param name="reader">Источник строк.</param>
        /// <param name="writer">Поток для подсказок.</param>
        public UserInput(TextReader reader, TextWriter writer)
        {
            this.reader = reader;
            this.writer = writer;
        }

        /// <summary>
        /// Выводит приглашение и читает строку без крайних пробелов.
        /// </summary>
        /// <param name="prompt">Текст приглашения.</param>
        /// <returns>Введённая строка или null при конце ввода.</returns>
        string? ReadLine(string prompt)
        {
            writer.Write(prompt + ": ");
            string? line = reader.ReadLine();
            EndOfInput = line == null;
            if (Console.IsInputRedirected || Console.IsOutputRedirected)
                writer.WriteLine();
            return line?.Trim();
        }

        /// <summary>
        /// Запрашивает номер пункта меню.
        /// </summary>
        /// <param name="max">Последний доступный номер.</param>
        /// <param name="prompt">Приглашение к выбору.</param>
        /// <returns>Номер пункта или ноль при отмене и конце ввода.</returns>
        public int ReadChoice(int max, string prompt = "Ваш выбор")
        {
            while (ReadText(prompt) is string text)
            {
                if (int.TryParse(text, out int number) && number >= 0 && number <= max)
                    return number;

                writer.WriteLine($"Введите номер от 0 до {max}.");
            }

            return 0;
        }

        /// <summary>
        /// Читает поле формы с возможностью отмены.
        /// </summary>
        /// <param name="prompt">Название поля.</param>
        /// <param name="required">Нужно ли обязательно заполнить поле.</param>
        /// <returns>Текст поля или null при отмене либо конце ввода.</returns>
        public string? ReadText(string prompt, bool required = false)
        {
            while (ReadLine(prompt) is string text)
            {
                if (text == "/отмена")
                {
                    writer.WriteLine("Операция отменена.");
                    return null;
                }

                if (!required || text.Length > 0)
                    return text;

                writer.WriteLine("Поле не может быть пустым.");
            }

            return null;
        }

        /// <summary>
        /// Читает оклад в рублях с точкой или запятой перед копейками.
        /// </summary>
        /// <returns>Оклад или null, если ввод прерван.</returns>
        public double? ReadSalary()
        {
            while (ReadText("Оклад в рублях") is string text)
            {
                text = text.Replace(',', '.');
                string[] parts = text.Split('.');
                if (parts.Length > 2 || parts[0] == "" ||
                    (parts.Length == 2 && (parts[1] == "" || parts[1].Length > 2)))
                {
                    writer.WriteLine("Пример оклада: 45000 или 45000,50.");
                    continue;
                }

                if (double.TryParse(text, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out double salary) && Employee.IsValidSalary(salary))
                    return salary;

                if (salary > Employee.MaxSalary)
                    writer.WriteLine("Введите не больше 13 цифр до запятой.");
                else
                    writer.WriteLine("Введите неотрицательную сумму, например 45000,50.");
            }

            return null;
        }

        /// <summary>
        /// Запрашивает необязательный год защиты.
        /// </summary>
        /// <param name="year">Год или null при пропуске поля.</param>
        /// <returns>Удалось ли завершить ввод поля без отмены.</returns>
        public bool TryReadYear(out int? year)
        {
            year = null;
            while (ReadText("Год защиты (ГГГГ)") is string text)
            {
                if (text.Length == 0)
                    return true;

                if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value)
                    && text.Length == 4 && value >= 1 && value <= DateTime.Today.Year)
                {
                    year = value;
                    return true;
                }

                writer.WriteLine("Укажите год четырьмя цифрами, не позднее текущего года.");
            }

            return false;
        }

        /// <summary>
        /// Запрашивает необязательную дату выдачи сертификата.
        /// </summary>
        /// <param name="date">Дата или null при пропуске поля.</param>
        /// <returns>Удалось ли завершить ввод поля без отмены.</returns>
        public bool TryReadDate(out DateOnly? date)
        {
            date = null;
            while (ReadText("Дата выдачи (ДД.ММ.ГГГГ)") is string text)
            {
                if (text.Length == 0)
                    return true;

                if (DateOnly.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateOnly value) && value <= DateOnly.FromDateTime(DateTime.Today))
                {
                    date = value;
                    return true;
                }

                writer.WriteLine("Укажите существующую дату не позднее сегодняшней, например 15.05.2024.");
            }

            return false;
        }
    }
}
