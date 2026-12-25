using BankServices;

namespace Employees
{
    /// <summary>
    /// Сотрудник предприятия.
    /// </summary>
    public abstract class Employee
    {
        IBankService bankService;

        /// <summary>Максимальный оклад с учётом двух знаков для копеек в пределах 15 значащих цифр double.</summary>
        public const double MaxSalary = 9_999_999_999_999.99;

        /// <summary>ФИО сотрудника.</summary>
        public string Name { get; }

        /// <summary>Оклад за месяц.</summary>
        public double BaseSalary { get; }

        /// <summary>Банк для перечисления зарплаты.</summary>
        public virtual IBankService BankService
        {
            get => bankService;
            set => bankService = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Задает данные сотрудника.
        /// </summary>
        /// <param name="name">ФИО</param>
        /// <param name="baseSalary">Оклад</param>
        /// <param name="bankService">Банк</param>
        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Заполните ФИО", nameof(name));
            if (!IsValidSalary(baseSalary))
                throw new ArgumentOutOfRangeException(nameof(baseSalary));

            Name = name.Trim();
            BaseSalary = baseSalary;
            this.bankService = bankService ?? throw new ArgumentNullException(nameof(bankService));
        }

        /// <summary>
        /// Проверяет, что оклад неотрицательный, укладывается в лимит и указан с точностью до копейки.
        /// </summary>
        /// <param name="salary">Оклад в рублях</param>
        /// <returns>true, если сумма в допустимых пределах и без долей копейки.</returns>
        public static bool IsValidSalary(double salary)
        {
            return salary >= 0 && salary <= MaxSalary && Math.Round(salary, 2) == salary;
        }

        /// <summary>
        /// Возвращает информацию о сотруднике.
        /// </summary>
        /// <returns>Должность и дополнительные характеристики.</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Считает зарплату с учетом комиссии банка.
        /// </summary>
        /// <returns>Сумма к выплате.</returns>
        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
