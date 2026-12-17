using System.Globalization;
using BankServices;
using Decorators;
using Employees;

namespace ConsoleApp
{
    /// <summary>
    /// Консольное меню для работы со списком сотрудников.
    /// </summary>
    public class Menu
    {
        private readonly List<Employee> employees = new();
        private readonly IBankService[] banks = { new Sberbank(), new Gazprombank() };
        private readonly UserInput input;
        private readonly TextWriter output;

        /// <summary>
        /// Подключает меню к потокам ввода и вывода.
        /// </summary>
        /// <param name="reader">Источник команд.</param>
        /// <param name="writer">Поток для меню и результатов.</param>
        public Menu(TextReader reader, TextWriter writer)
        {
            input = new UserInput(reader, writer);
            output = writer;
        }

        /// <summary>
        /// Показывает главное меню до выхода или конца ввода.
        /// </summary>
        public void Run()
        {
            while (!input.EndOfInput)
            {
                output.WriteLine();
                output.WriteLine("=== Сотрудники предприятия ===");
                output.WriteLine("1 - Добавить сотрудника");
                output.WriteLine("2 - Выбрать сотрудника");
                output.WriteLine("3 - Показать всех с выплатами");
                output.WriteLine("0 - Выход");

                switch (input.ReadChoice(3))
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        SelectEmployee();
                        break;
                    case 3:
                        ShowEmployees();
                        break;
                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Запрашивает данные и добавляет сотрудника после выбора банка.
        /// </summary>
        private void AddEmployee()
        {
            output.WriteLine("Должность: 1 - Инженер, 2 - Менеджер, 3 - Учёный, 0 - Назад");
            int position = input.ReadChoice(3);
            if (position == 0)
                return;

            output.WriteLine("Для отмены введите /отмена.");
            string? name = input.ReadText("ФИО", required: true);
            if (name == null)
                return;

            decimal? salary = input.ReadSalary();
            if (salary == null)
                return;

            IBankService? bank = ChooseBank();
            if (bank == null)
                return;

            Employee employee = position switch
            {
                1 => new Engineer(name, salary.Value, bank),
                2 => new Manager(name, salary.Value, bank),
                _ => new Scientist(name, salary.Value, bank)
            };

            employees.Add(employee);
            output.WriteLine($"Добавлен сотрудник №{employees.Count}.");
            PrintEmployee(employee);
        }

        /// <summary>
        /// Показывает доступные банки для перевода зарплаты.
        /// </summary>
        /// <returns>Выбранный сервис или null при отмене.</returns>
        private IBankService? ChooseBank()
        {
            for (int i = 0; i < banks.Length; i++)
                output.WriteLine($"{i + 1} - {banks[i].Name}");
            output.WriteLine("0 - Отмена");

            int number = input.ReadChoice(banks.Length, "Банк");
            return number == 0 ? null : banks[number - 1];
        }

        /// <summary>
        /// Выводит пронумерованный список сотрудников.
        /// </summary>
        /// <param name="showPayments">Включать ли в список оклады и выплаты.</param>
        private void ShowEmployees(bool showPayments = true)
        {
            if (employees.Count == 0)
            {
                output.WriteLine("Список пуст. Добавьте сотрудника в главном меню.");
                return;
            }

            for (int i = 0; i < employees.Count; i++)
            {
                output.Write($"{i + 1}. ");
                if (showPayments)
                    PrintEmployee(employees[i]);
                else
                    output.WriteLine($"{employees[i].Name} — {employees[i].GetInfo()}");
            }
        }

        /// <summary>
        /// Показывает описание и расчёт зарплаты одного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник для вывода.</param>
        private void PrintEmployee(Employee employee)
        {
            CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");
            string salary = employee.BaseSalary.ToString("F2", culture);
            string payment = employee.CalculateSalary().ToString("F2", culture);

            output.WriteLine($"{employee.Name} — {employee.GetInfo()}");
            output.WriteLine($"   Оклад: {salary} руб. | {employee.BankService.Name} | К выплате: {payment} руб.");
        }

        /// <summary>
        /// Открывает карточку сотрудника по его номеру в списке.
        /// </summary>
        private void SelectEmployee()
        {
            ShowEmployees(showPayments: false);
            if (employees.Count == 0)
                return;

            int number = input.ReadChoice(employees.Count, "Номер сотрудника (0 - назад)");
            if (number == 0)
                return;

            Employee employee = employees[number - 1];
            while (!input.EndOfInput)
            {
                output.WriteLine();
                output.WriteLine($"=== Сотрудник №{number} ===");
                PrintEmployee(employee);
                output.WriteLine("1 - Добавить учёную степень");
                output.WriteLine("2 - Добавить английский уровня Intermediate");
                output.WriteLine("3 - Сменить банк");
                output.WriteLine("0 - Назад");

                switch (input.ReadChoice(3))
                {
                    case 1:
                        AddDegree(employee);
                        break;
                    case 2:
                        AddEnglish(employee);
                        break;
                    case 3:
                        IBankService? bank = ChooseBank();
                        if (bank != null)
                            employee.BankService = bank;
                        break;
                    case 0:
                        return;
                }
            }
        }

        /// <summary>
        /// Запрашивает сведения о защите и добавляет учёную степень.
        /// </summary>
        /// <param name="employee">Выбранный сотрудник.</param>
        private void AddDegree(Employee employee)
        {
            output.WriteLine("Enter - пропустить поле, /отмена - отменить добавление.");
            string? area = input.ReadText("Область наук");
            if (area == null)
                return;

            string? title = input.ReadText("Тема диссертации");
            if (title == null || !input.TryReadYear(out int? year))
                return;

            employee.AddCharacteristic(new AcademicDegree(employee.Info, area, title, year));
        }

        /// <summary>
        /// Запрашивает сведения о сертификате и добавляет уровень языка.
        /// </summary>
        /// <param name="employee">Выбранный сотрудник.</param>
        private void AddEnglish(Employee employee)
        {
            output.WriteLine("Enter - пропустить поле, /отмена - отменить добавление.");
            string? name = input.ReadText("Название сертификата");
            if (name == null || !input.TryReadDate(out DateOnly? date))
                return;

            employee.AddCharacteristic(new IntermediateEnglishCertificate(employee.Info, name, date));
        }
    }
}
