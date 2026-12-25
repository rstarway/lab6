using BankServices;

namespace Employees
{
    /// <summary>
    /// Создает сотрудников по выбранной должности.
    /// </summary>
    public class EmployeeFactory
    {
        readonly List<(string Title, Func<string, double, IBankService, Employee> Create)> positions = new();

        /// <summary>Количество должностей, доступных при создании сотрудника.</summary>
        public int PositionCount => positions.Count;

        /// <summary>Добавляет штатные должности в порядке выбора в меню.</summary>
        public EmployeeFactory()
        {
            RegisterPosition("Инженер", (name, salary, bank) => new Engineer(name, salary, bank));
            RegisterPosition("Менеджер", (name, salary, bank) => new Manager(name, salary, bank));
            RegisterPosition("Учёный", (name, salary, bank) => new Scientist(name, salary, bank));
        }

        /// <summary>Связывает название новой должности со способом создания сотрудника.</summary>
        /// <param name="title">Название должности в списке.</param>
        /// <param name="create">Создаёт сотрудника по имени, окладу и банку.</param>
        public void RegisterPosition(string title, Func<string, double, IBankService, Employee> create)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentNullException.ThrowIfNull(create);
            positions.Add((title, create));
        }

        /// <summary>Возвращает название должности для показа в меню.</summary>
        /// <param name="position">Номер должности, начиная с единицы.</param>
        /// <returns>Название выбранной должности.</returns>
        public string GetPositionName(int position)
        {
            return positions[position - 1].Title;
        }

        /// <summary>Возвращает сотрудника указанной должности.</summary>
        /// <param name="position">Номер должности, начиная с единицы.</param>
        /// <param name="name">ФИО</param>
        /// <param name="salary">Оклад</param>
        /// <param name="bank">Банк</param>
        /// <returns>Новый сотрудник.</returns>
        public Employee Create(int position, string name, double salary, IBankService bank)
        {
            if (position < 1 || position > PositionCount)
                throw new ArgumentOutOfRangeException(nameof(position));

            return positions[position - 1].Create(name, salary, bank);
        }
    }
}
