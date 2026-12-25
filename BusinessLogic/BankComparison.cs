using BankServices;
using Employees;

namespace BusinessLogic
{
    /// <summary>
    /// Сравнение выплат через разные банки.
    /// </summary>
    public class BankComparison
    {
        /// <summary>Ведомость по выбранным у сотрудников банкам.</summary>
        public SalaryReport Current { get; }

        /// <summary>Ведомости по каждому банку.</summary>
        public List<SalaryReport> Reports { get; } = new List<SalaryReport>();

        /// <summary>Банки с наибольшей суммой выплат.</summary>
        public List<string> BestBanks { get; } = new List<string>();

        /// <summary>Разница между наибольшей и наименьшей выплатой.</summary>
        public decimal Difference { get; }

        /// <summary>
        /// Сравнивает банки для одного или нескольких сотрудников.
        /// </summary>
        /// <param name="employees">Сотрудники</param>
        /// <param name="banks">Доступные банки</param>
        public BankComparison(List<Employee> employees, List<IBankService> banks)
        {
            Current = new SalaryReport(employees);
            if (employees.Count == 0 || banks.Count == 0)
                return;

            decimal max = decimal.MinValue;
            decimal min = decimal.MaxValue;
            foreach (IBankService bank in banks)
            {
                SalaryReport report = new SalaryReport(employees, bank);
                Reports.Add(report);

                if (report.TotalPayment > max)
                {
                    max = report.TotalPayment;
                    BestBanks.Clear();
                }
                if (report.TotalPayment == max)
                    BestBanks.Add(bank.Name);
                if (report.TotalPayment < min)
                    min = report.TotalPayment;
            }
            Difference = max - min;
        }

        /// <summary>Сравнивает выплату с текущей ведомостью.</summary>
        /// <param name="report">Ведомость для одного банка</param>
        /// <returns>На сколько изменится выплата.</returns>
        public decimal GetChange(SalaryReport report)
        {
            return report.TotalPayment - Current.TotalPayment;
        }
    }
}
