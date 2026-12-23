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
        private readonly List<IBankService> banks = new();
        private readonly List<(string Title, Func<string, decimal, IBankService, Employee> Create)> positions = new();
        private readonly List<(string Title, Action<Employee> Execute)> actions = new();
        private readonly UserInput input;
        private readonly TextWriter output;

        /// <summary>
        /// Настраивает потоки ввода и вывода, должности, банки и команды карточки.
        /// </summary>
        /// <param name="reader">Источник команд.</param>
        /// <param name="writer">Поток для меню и результатов.</param>
        public Menu(TextReader reader, TextWriter writer)
        {
            input = new UserInput(reader, writer);
            output = writer;

            RegisterPosition("Инженер", (name, salary, bank) => new Engineer(name, salary, bank));
            RegisterPosition("Менеджер", (name, salary, bank) => new Manager(name, salary, bank));
            RegisterPosition("Учёный", (name, salary, bank) => new Scientist(name, salary, bank));

            RegisterBank(new Sberbank());
            RegisterBank(new Gazprombank());

            RegisterAction("Добавить учёную степень", AddDegree);
            RegisterAction("Добавить английский уровня Intermediate", AddEnglish);
            RegisterAction("Сменить банк", ChangeBank);
        }

        /// <summary>
        /// Добавляет должность в список при оформлении сотрудника.
        /// </summary>
        /// <param name="title">Название должности в меню.</param>
        /// <param name="create">Создаёт сотрудника по имени, окладу и выбранному банку.</param>
        public void RegisterPosition(string title, Func<string, decimal, IBankService, Employee> create)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentNullException.ThrowIfNull(create);
            positions.Add((title, create));
        }

        /// <summary>
        /// Делает банк доступным при добавлении сотрудника и смене банка.
        /// </summary>
        /// <param name="bank">Сервис для расчёта выплаты.</param>
        public void RegisterBank(IBankService bank)
        {
            ArgumentNullException.ThrowIfNull(bank);
            banks.Add(bank);
        }

        /// <summary>
        /// Добавляет команду в карточку сотрудника.
        /// </summary>
        /// <param name="title">Название команды.</param>
        /// <param name="execute">Действие над выбранным сотрудником.</param>
        public void RegisterAction(string title, Action<Employee> execute)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentNullException.ThrowIfNull(execute);
            actions.Add((title, execute));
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
            output.Write("Должность: ");
            for (int i = 0; i < positions.Count; i++)
                output.Write($"{i + 1} - {positions[i].Title}, ");
            output.WriteLine("0 - Назад");
            int position = input.ReadChoice(positions.Count);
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

            Employee employee = positions[position - 1].Create(name, salary.Value, bank);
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
            for (int i = 0; i < banks.Count; i++)
                output.WriteLine($"{i + 1} - {banks[i].Name}");
            output.WriteLine("0 - Отмена");

            int number = input.ReadChoice(banks.Count, "Банк");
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
                for (int i = 0; i < actions.Count; i++)
                    output.WriteLine($"{i + 1} - {actions[i].Title}");
                output.WriteLine("0 - Назад");

                int choice = input.ReadChoice(actions.Count);
                if (choice == 0)
                    return;

                actions[choice - 1].Execute(employee);
            }
        }

        /// <summary>
        /// При отмене выбора оставляет прежний банк сотрудника.
        /// </summary>
        /// <param name="employee">Выбранный сотрудник.</param>
        private void ChangeBank(Employee employee)
        {
            IBankService? bank = ChooseBank();
            if (bank != null)
                employee.BankService = bank;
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
