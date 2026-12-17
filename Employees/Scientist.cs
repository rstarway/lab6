using BankServices;

namespace Employees
{
    /// <summary>
    /// Учёный предприятия.
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Задаёт должность «Учёный».
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        public Scientist(string name, decimal baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService, "Учёный")
        {
        }
    }
}
