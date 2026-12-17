using BankServices;
using Decorators;

namespace Employees
{
    /// <summary>
    /// Сотрудник предприятия с окладом и выбранным банком.
    /// </summary>
    public abstract class Employee
    {
        private IBankService bankService;

        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Месячный оклад до удержания комиссии.
        /// </summary>
        public decimal BaseSalary { get; }

        /// <summary>
        /// Сервис, через который перечисляется зарплата.
        /// </summary>
        public IBankService BankService
        {
            get => bankService;
            set => bankService = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Текущее описание сотрудника со всеми характеристиками.
        /// </summary>
        public IEmployeeInfo Info { get; private set; }

        /// <summary>
        /// Создаёт сотрудника без дополнительных характеристик.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        /// <param name="position">Название должности.</param>
        protected Employee(string name, decimal baseSalary, IBankService bankService, string position)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            if (!IsValidSalary(baseSalary))
                throw new ArgumentOutOfRangeException(nameof(baseSalary));

            Name = name.Trim();
            BaseSalary = baseSalary;
            this.bankService = bankService ?? throw new ArgumentNullException(nameof(bankService));
            Info = new PositionInfo(position);
        }

        /// <summary>
        /// Проверяет сумму и точность оклада.
        /// </summary>
        /// <param name="salary">Введённый оклад.</param>
        /// <returns>Можно ли рассчитать выплату без потери точности.</returns>
        public static bool IsValidSalary(decimal salary)
        {
            // Из 28 значащих цифр decimal оставляем две на копейки и три на ставку банка.
            return salary >= 0 && salary < 1e23m && Math.Round(salary, 2) == salary;
        }

        /// <summary>
        /// Добавляет характеристику к текущему описанию этого сотрудника.
        /// </summary>
        /// <param name="decorator">Декоратор поверх текущего описания.</param>
        public void AddCharacteristic(EmployeeDecorator decorator)
        {
            ArgumentNullException.ThrowIfNull(decorator);
            if (!ReferenceEquals(decorator.Inner, Info))
                throw new ArgumentException("Характеристика создана для другого или устаревшего описания.",
                    nameof(decorator));

            Info = decorator;
        }

        /// <summary>
        /// Запрашивает полное описание сотрудника.
        /// </summary>
        /// <returns>Должность и характеристики в порядке добавления.</returns>
        public string GetInfo()
        {
            return Info.GetInfo();
        }

        /// <summary>
        /// Рассчитывает зарплату через выбранный банк.
        /// </summary>
        /// <returns>Сумма к перечислению.</returns>
        public decimal CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
