using System.Globalization;
using BankServices;
using Commands;
using Decorators;
using Employees;

namespace ConsoleApp
{
    /// <summary>
    /// Консольное меню для работы со списком сотрудников.
    /// </summary>
    public class Menu
    {
        readonly List<EmployeeCard> cards = new();
        readonly List<IBankService> banks = new();
        readonly List<(string Title, Action<EmployeeCard> Execute)> actions = new();
        readonly EmployeeFactory factory = new();
        readonly ReportView reports;
        readonly UserInput input;
        readonly TextWriter output;

        /// <summary>
        /// Настраивает ввод и вывод, банки и действия в карточке сотрудника.
        /// </summary>
        /// <param name="reader">Ввод</param>
        /// <param name="writer">Вывод</param>
        public Menu(TextReader reader, TextWriter writer)
        {
            input = new UserInput(reader, writer);
            output = writer;
            reports = new ReportView(writer);
            RegisterBank(new Sberbank());
            RegisterBank(new Gazprombank());

            RegisterAction("Добавить учёную степень", AddDegree);
            RegisterAction("Добавить английский уровня Intermediate", AddEnglish);
            RegisterAction("Сменить банк", ChangeBank);
            RegisterAction("Отменить последнее изменение", Undo);
            RegisterAction("Сравнить банки для сотрудника", card => reports.CompareEmployee(card.Employee, banks));
        }

        /// <summary>Добавляет должность в список при оформлении сотрудника.</summary>
        /// <param name="title">Название должности в меню.</param>
        /// <param name="create">Способ создания сотрудника с выбранной должностью.</param>
        public void RegisterPosition(string title, Func<string, double, IBankService, Employee> create)
        {
            factory.RegisterPosition(title, create);
        }

        /// <summary>Добавляет в карточку действие со следующим свободным номером.</summary>
        /// <param name="title">Название пункта меню.</param>
        /// <param name="execute">Действие над выбранной карточкой.</param>
        public void RegisterAction(string title, Action<EmployeeCard> execute)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentNullException.ThrowIfNull(execute);
            actions.Add((title, execute));
        }

        /// <summary>Добавляет банк в список для выбора.</summary>
        /// <param name="bank">Банк</param>
        public void RegisterBank(IBankService bank)
        {
            if (bank == null)
                throw new ArgumentNullException(nameof(bank));
            banks.Add(bank);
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
                output.WriteLine("4 - Зарплатная ведомость");
                output.WriteLine("5 - Сравнить банки для предприятия");
                output.WriteLine("0 - Выход");

                switch (input.ReadChoice(5))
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
                    case 4:
                        ShowReport(false);
                        break;
                    case 5:
                        ShowReport(true);
                        break;
                    case 0:
                        return;
                }
            }
        }

        /// <summary>Собирает сотрудников из карточек для отчета.</summary>
        /// <param name="compareBanks">Нужно ли сравнить банки</param>
        void ShowReport(bool compareBanks)
        {
            if (cards.Count == 0)
            {
                output.WriteLine("Список пуст. Добавьте сотрудника в главном меню.");
                return;
            }

            List<Employee> employees = new List<Employee>();
            foreach (EmployeeCard card in cards)
                employees.Add(card.Employee);

            if (compareBanks)
                reports.CompareCompany(employees, banks);
            else
                reports.ShowReport(employees);
        }

        /// <summary>
        /// Запрашивает данные и добавляет сотрудника после выбора банка.
        /// </summary>
        void AddEmployee()
        {
            output.WriteLine("Должность:");
            for (int i = 1; i <= factory.PositionCount; i++)
                output.WriteLine($"{i} - {factory.GetPositionName(i)}");
            output.WriteLine("0 - Назад");
            int position = input.ReadChoice(factory.PositionCount);
            if (position == 0)
                return;

            output.WriteLine("Для отмены введите /отмена.");
            string? name = input.ReadText("ФИО", required: true);
            if (name == null)
                return;

            double? salary = input.ReadSalary();
            if (salary == null)
                return;

            IBankService? bank = ChooseBank();
            if (bank == null)
                return;

            Employee employee = factory.Create(position, name, salary.Value, bank);
            cards.Add(new EmployeeCard(employee));
            output.WriteLine($"Добавлен сотрудник №{cards.Count}.");
            PrintEmployee(employee);
        }

        /// <summary>
        /// Показывает доступные банки для перевода зарплаты.
        /// </summary>
        /// <returns>Выбранный сервис или null при отмене.</returns>
        IBankService? ChooseBank()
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
        void ShowEmployees(bool showPayments = true)
        {
            if (cards.Count == 0)
            {
                output.WriteLine("Список пуст. Добавьте сотрудника в главном меню.");
                return;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                output.Write($"{i + 1}. ");
                if (showPayments)
                    PrintEmployee(cards[i].Employee);
                else
                    output.WriteLine($"{cards[i].Employee.Name} — {cards[i].Employee.GetInfo()}");
            }
        }

        /// <summary>
        /// Показывает описание и расчёт зарплаты одного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник для вывода.</param>
        void PrintEmployee(Employee employee)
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
        void SelectEmployee()
        {
            ShowEmployees(showPayments: false);
            if (cards.Count == 0)
                return;

            int number = input.ReadChoice(cards.Count, "Номер сотрудника (0 - назад)");
            if (number == 0)
                return;

            EmployeeCard card = cards[number - 1];
            while (!input.EndOfInput)
            {
                output.WriteLine();
                output.WriteLine($"=== Сотрудник №{number} ===");
                PrintEmployee(card.Employee);
                string last = card.LastChange();
                output.WriteLine(last == "" ? "История пуста." : "Последнее изменение: " + last);
                for (int i = 0; i < actions.Count; i++)
                    output.WriteLine($"{i + 1} - {actions[i].Title}");
                output.WriteLine("0 - Назад");

                int choice = input.ReadChoice(actions.Count);
                if (choice == 0)
                    return;

                actions[choice - 1].Execute(card);
            }
        }

        /// <summary>Предлагает сменить банк и сообщает о повторном выборе.</summary>
        /// <param name="card">Карточка выбранного сотрудника.</param>
        void ChangeBank(EmployeeCard card)
        {
            IBankService? bank = ChooseBank();
            if (bank != null && !card.ChangeBank(bank))
                output.WriteLine("Этот банк уже выбран.");
        }

        /// <summary>Отменяет последнее изменение и сообщает результат.</summary>
        /// <param name="card">Карточка выбранного сотрудника.</param>
        void Undo(EmployeeCard card)
        {
            output.WriteLine(card.Undo() ? "Изменение отменено." : "Нет изменений для отмены.");
        }

        /// <summary>
        /// Запрашивает сведения о защите и добавляет учёную степень.
        /// </summary>
        /// <param name="card">Карточка сотрудника</param>
        void AddDegree(EmployeeCard card)
        {
            output.WriteLine("Enter - пропустить поле, /отмена - отменить добавление.");
            string? area = input.ReadText("Область наук");
            if (area == null)
                return;

            string? title = input.ReadText("Тема диссертации");
            if (title == null || !input.TryReadYear(out int? year))
                return;

            card.AddCharacteristic(new AcademicDegree(card.Employee, area, title, year));
        }

        /// <summary>
        /// Запрашивает сведения о сертификате и добавляет уровень языка.
        /// </summary>
        /// <param name="card">Карточка сотрудника</param>
        void AddEnglish(EmployeeCard card)
        {
            output.WriteLine("Enter - пропустить поле, /отмена - отменить добавление.");
            string? name = input.ReadText("Название сертификата");
            if (name == null || !input.TryReadDate(out DateOnly? date))
                return;

            card.AddCharacteristic(new IntermediateEnglishCertificate(card.Employee, name, date));
        }
    }
}
