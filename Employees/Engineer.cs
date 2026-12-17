using BankServices;

namespace Employees
{
    /// <summary>
    /// Инженер предприятия.
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        /// Задаёт должность «Инженер».
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        public Engineer(string name, decimal baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService, "Инженер")
        {
        }
    }
}
