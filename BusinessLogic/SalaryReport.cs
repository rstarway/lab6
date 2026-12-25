using BankServices;
using Employees;

namespace BusinessLogic
{
    /// <summary>
    /// Зарплатная ведомость за месяц.
    /// </summary>
    public class SalaryReport
    {
        /// <summary>Общий банк для расчета или null, если у каждого свой банк.</summary>
        public string? BankName { get; }

        /// <summary>Выплаты по сотрудникам.</summary>
        public List<SalaryRow> Rows { get; } = new List<SalaryRow>();

        /// <summary>Сумма окладов.</summary>
        public decimal TotalSalary { get; }

        /// <summary>Сумма выплат.</summary>
        public decimal TotalPayment { get; }

        /// <summary>Сумма комиссий.</summary>
        public decimal TotalCommission => TotalSalary - TotalPayment;

        /// <summary>
        /// Составляет ведомость по текущим банкам или по одному банку для всех.
        /// </summary>
        /// <param name="employees">Список сотрудников</param>
        /// <param name="bank">Банк для сравнения</param>
        public SalaryReport(List<Employee> employees, IBankService? bank = null)
        {
            BankName = bank?.Name;
            foreach (Employee employee in employees)
            {
                SalaryRow row = new SalaryRow(employee, bank ?? employee.BankService);
                Rows.Add(row);
                TotalSalary += row.Salary;
                TotalPayment += row.Payment;
            }
        }
    }
}
