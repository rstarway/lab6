using BankServices;
using Employees;

namespace BusinessLogic
{
    /// <summary>
    /// Строка зарплатной ведомости.
    /// </summary>
    public class SalaryRow
    {
        /// <summary>ФИО сотрудника.</summary>
        public string Name { get; }

        /// <summary>Название банка.</summary>
        public string BankName { get; }

        /// <summary>Месячный оклад.</summary>
        public decimal Salary { get; }

        /// <summary>Сумма к выплате.</summary>
        public decimal Payment { get; }

        /// <summary>Удержанная комиссия.</summary>
        public decimal Commission => Salary - Payment;

        /// <summary>
        /// Считает выплату сотруднику через указанный банк.
        /// </summary>
        /// <param name="employee">Сотрудник</param>
        /// <param name="bank">Банк для расчета</param>
        public SalaryRow(Employee employee, IBankService bank)
        {
            Name = employee.Name;
            BankName = bank.Name;
            Salary = (decimal)employee.BaseSalary;
            Payment = (decimal)bank.CalculateSalary(employee.BaseSalary);
        }
    }
}
