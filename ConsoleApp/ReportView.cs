using System.Globalization;
using BankServices;
using BusinessLogic;
using Employees;

namespace ConsoleApp
{
    /// <summary>
    /// Вывод ведомости и сравнения банков.
    /// </summary>
    class ReportView
    {
        TextWriter output;
        CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");

        /// <summary>Задает поток вывода отчетов.</summary>
        /// <param name="output">Вывод</param>
        public ReportView(TextWriter output)
        {
            this.output = output;
        }

        /// <summary>Выводит выплаты по сотрудникам и итог за месяц.</summary>
        /// <param name="employees">Список сотрудников</param>
        public void ShowReport(List<Employee> employees)
        {
            SalaryReport report = new SalaryReport(employees);
            output.WriteLine();
            output.WriteLine("=== Зарплатная ведомость за месяц ===");
            for (int i = 0; i < report.Rows.Count; i++)
            {
                SalaryRow row = report.Rows[i];
                output.WriteLine($"{i + 1}. {row.Name} | {row.BankName}");
                PrintAmounts(row.Salary, row.Commission, row.Payment);
            }

            output.WriteLine("Итого по предприятию");
            PrintAmounts(report.TotalSalary, report.TotalCommission, report.TotalPayment);
        }

        /// <summary>Выводит оклад, комиссию и выплату в рублях.</summary>
        /// <param name="salary">Оклад</param>
        /// <param name="commission">Комиссия</param>
        /// <param name="payment">Выплата</param>
        void PrintAmounts(decimal salary, decimal commission, decimal payment)
        {
            output.WriteLine(string.Format(culture,
                "   Оклад: {0:F2} руб. | Комиссия: {1:F2} руб. | К выплате: {2:F2} руб.",
                salary, commission, payment));
        }

        /// <summary>Сравнивает банки в карточке сотрудника.</summary>
        /// <param name="employee">Выбранный сотрудник</param>
        /// <param name="banks">Доступные банки</param>
        public void CompareEmployee(Employee employee, List<IBankService> banks)
        {
            output.WriteLine();
            output.WriteLine("=== Сравнение банков для сотрудника ===");
            output.WriteLine(employee.Name + " — " + employee.GetInfo());
            output.WriteLine("Текущий банк: " + employee.BankService.Name);
            ShowComparison(new List<Employee> { employee }, banks);
        }

        /// <summary>Показывает выплаты при переводе всех сотрудников в один банк.</summary>
        /// <param name="employees">Список сотрудников</param>
        /// <param name="banks">Доступные банки</param>
        public void CompareCompany(List<Employee> employees, List<IBankService> banks)
        {
            output.WriteLine();
            output.WriteLine("=== Сравнение банков для предприятия ===");
            output.WriteLine("Количество сотрудников: " + employees.Count);
            output.WriteLine("Расчёт при переводе всех сотрудников в один банк. Банки в карточках не меняются.");
            ShowComparison(employees, banks);
        }

        /// <summary>Выводит разницу с текущими выплатами для каждого банка.</summary>
        /// <param name="employees">Сотрудники</param>
        /// <param name="banks">Доступные банки</param>
        void ShowComparison(List<Employee> employees, List<IBankService> banks)
        {
            BankComparison comparison = new BankComparison(employees, banks);
            SalaryReport current = comparison.Current;
            output.WriteLine("Сейчас");
            PrintAmounts(current.TotalSalary, current.TotalCommission, current.TotalPayment);

            foreach (SalaryReport report in comparison.Reports)
            {
                string change = comparison.GetChange(report).ToString("+0.00;-0.00;0.00", culture);
                output.WriteLine(report.BankName + " (изменение выплаты: " + change + " руб.)");
                PrintAmounts(report.TotalSalary, report.TotalCommission, report.TotalPayment);
            }

            if (comparison.BestBanks.Count == 1)
                output.WriteLine("Банк с наибольшей выплатой: " + comparison.BestBanks[0]);
            else
                output.WriteLine("Банки с одинаковой максимальной выплатой: " + string.Join(", ", comparison.BestBanks));
            output.WriteLine("Разница между максимумом и минимумом: " +
                comparison.Difference.ToString("F2", culture) + " руб.");
        }
    }
}
