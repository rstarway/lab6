using BankServices;

namespace Employees
{
    /// <summary>
    /// Учёный предприятия.
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Задает данные сотрудника.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        public Scientist(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <inheritdoc/>
        public override string GetInfo()
        {
            return "Учёный";
        }
    }
}
