using BankServices;
using BusinessLogic;
using Commands;
using Decorators;
using Employees;
using Xunit;

namespace Lab6.Tests
{
    /// <summary>Проверки ведомости и сравнения банков.</summary>
    public class ReportTests
    {
        /// <summary>В ведомости у каждого сотрудника свой банк.</summary>
        [Fact]
        public void ReportUsesCurrentBanks()
        {
            var employees = new List<Employee>
            {
                new Engineer("Иванов", 60000, new Sberbank()),
                new Manager("Петров", 80000, new Gazprombank()),
                new Scientist("Сидоров", 50000, new Sberbank())
            };

            var report = new SalaryReport(employees);
            Assert.Equal(3, report.Rows.Count);
            Assert.Equal("Петров", report.Rows[1].Name);
            Assert.Equal("Газпромбанк", report.Rows[1].BankName);
            Assert.Equal(1200m, report.Rows[1].Commission);
            Assert.Equal(78800m, report.Rows[1].Payment);
            Assert.Equal(190000m, report.TotalSalary);
            Assert.Equal(2300m, report.TotalCommission);
            Assert.Equal(187700m, report.TotalPayment);
        }

        /// <summary>В итог попадают уже округленные выплаты сотрудников.</summary>
        [Fact]
        public void EachPaymentIsRoundedSeparately()
        {
            var bank = new Sberbank();
            var employees = new List<Employee>
            {
                new Manager("Иванов", 100.50, bank),
                new Engineer("Иванов", 100.50, bank)
            };

            var report = new SalaryReport(employees);
            Assert.Equal(99.50m, report.Rows[0].Payment);
            Assert.Equal(199m, report.TotalPayment);
            Assert.Equal(2m, report.TotalCommission);
        }

        /// <summary>Разница с текущими выплатами считается отдельно для каждого банка.</summary>
        [Fact]
        public void CompanyComparisonShowsGainAndLoss()
        {
            var banks = new List<IBankService> { new Gazprombank(), new Sberbank() };
            var employees = new List<Employee>
            {
                new Engineer("Иванов", 60000, banks[1]),
                new Manager("Петров", 80000, banks[0]),
                new Scientist("Сидоров", 50000, banks[1])
            };

            var comparison = new BankComparison(employees, banks);
            Assert.Equal(187700m, comparison.Current.TotalPayment);
            Assert.Equal(187150m, comparison.Reports[0].TotalPayment);
            Assert.Equal(188100m, comparison.Reports[1].TotalPayment);
            Assert.Equal(-550m, comparison.GetChange(comparison.Reports[0]));
            Assert.Equal(400m, comparison.GetChange(comparison.Reports[1]));
            Assert.Equal("Сбербанк", Assert.Single(comparison.BestBanks));
            Assert.Equal(950m, comparison.Difference);
            Assert.Same(banks[1], employees[0].BankService);
            Assert.Same(banks[0], employees[1].BankService);
        }

        /// <summary>Просмотр отчета не меняет сотрудника и не мешает отмене.</summary>
        [Fact]
        public void ComparisonKeepsDecoratorsAndHistory()
        {
            var banks = new List<IBankService> { new Sberbank(), new Gazprombank() };
            var card = new EmployeeCard(new Engineer("Иванов", 60000, banks[0]));
            var degree = new AcademicDegree(card.Employee, "Физика");
            card.AddCharacteristic(degree);
            card.ChangeBank(banks[1]);

            var employees = new List<Employee> { card.Employee };
            var comparison = new BankComparison(employees, banks);
            Assert.Equal(300m, comparison.Difference);
            Assert.Same(degree, card.Employee);
            Assert.Same(banks[1], card.Employee.BankService);
            Assert.True(card.Undo());
            Assert.Same(banks[0], card.Employee.BankService);
            Assert.Equal(59400m, new SalaryReport(employees).TotalPayment);
            Assert.Equal(59100m, comparison.Current.TotalPayment);
            Assert.True(card.Undo());
            Assert.Equal("Инженер", card.Employee.GetInfo());
            Assert.False(card.Undo());
        }

        /// <summary>При равных выплатах показываются оба банка.</summary>
        [Fact]
        public void EqualPaymentsKeepBothBanks()
        {
            var banks = new List<IBankService> { new Sberbank(), new Gazprombank() };
            var employees = new List<Employee> { new Engineer("Вера", 0, banks[0]) };
            var comparison = new BankComparison(employees, banks);

            Assert.Equal(0m, comparison.Difference);
            Assert.Equal(new[] { "Сбербанк", "Газпромбанк" }, comparison.BestBanks);
        }

        /// <summary>Без сотрудников нет выплат и банка с лучшим результатом.</summary>
        [Fact]
        public void EmptyCompanyHasNoBestBank()
        {
            var banks = new List<IBankService> { new Sberbank(), new Gazprombank() };
            var comparison = new BankComparison(new List<Employee>(), banks);

            Assert.Empty(comparison.Current.Rows);
            Assert.Equal(0m, comparison.Current.TotalPayment);
            Assert.Empty(comparison.BestBanks);
        }
    }
}
