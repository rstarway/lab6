using BankServices;

namespace Employees
{
    /// <summary>
    /// Инженер предприятия.
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        /// Задает данные сотрудника.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        public Engineer(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <inheritdoc/>
        public override string GetInfo()
        {
            return "Инженер";
        }
    }
}
