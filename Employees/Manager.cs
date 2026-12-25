using BankServices;

namespace Employees
{
    /// <summary>
    /// Менеджер предприятия.
    /// </summary>
    public class Manager : Employee
    {
        /// <summary>
        /// Задает данные сотрудника.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        public Manager(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <inheritdoc/>
        public override string GetInfo()
        {
            return "Менеджер";
        }
    }
}
