using BankServices;

namespace Employees
{
    /// <summary>
    /// Менеджер предприятия.
    /// </summary>
    public class Manager : Employee
    {
        /// <summary>
        /// Задаёт должность «Менеджер».
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <param name="bankService">Банк для перевода зарплаты.</param>
        public Manager(string name, decimal baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService, "Менеджер")
        {
        }
    }
}
