using BankServices;
using Decorators;
using Employees;
using Xunit;

namespace Lab6.Tests
{
    /// <summary>
    /// Проверки расчёта выплат и замены банковского сервиса.
    /// </summary>
    public class SalaryTests
    {
        /// <summary>
        /// Повторный расчёт и смена банка не меняют оклад или описание.
        /// </summary>
        [Fact]
        public void SwitchingBanksAlwaysUsesBaseSalary()
        {
            Employee employee = new Manager("Павел", 60000, new Sberbank());
            employee = new AcademicDegree(employee, "Экономика");
            string description = employee.GetInfo();

            Assert.Equal(59400, employee.CalculateSalary());
            Assert.Equal(59400, employee.CalculateSalary());
            employee.BankService = new Gazprombank();
            Assert.Equal(59100, employee.CalculateSalary());
            employee.BankService = new Sberbank();
            Assert.Equal(59400, employee.CalculateSalary());

            Assert.Equal(60000, employee.BaseSalary);
            Assert.Equal(description, employee.GetInfo());
        }

        /// <summary>
        /// Округляется выплата после вычета комиссии, половина копейки идёт вверх.
        /// </summary>
        [Fact]
        public void OnlyFinalPaymentIsRounded()
        {
            IBankService sber = new Sberbank();
            IBankService gazprom = new Gazprombank();

            Assert.Equal(1.49, sber.CalculateSalary(1.50));
            Assert.Equal(0.99, gazprom.CalculateSalary(1));
            Assert.Equal(12160.48, gazprom.CalculateSalary(12345.67));
            Assert.Equal(12222.21, sber.CalculateSalary(12345.67));
        }

        /// <summary>Округление при выплате половины копейки.</summary>
        [Fact]
        public void HalfKopeckIsRoundedUp()
        {
            Assert.Equal(0.50, new Sberbank().CalculateSalary(0.50));
            Assert.Equal(2.96, new Gazprombank().CalculateSalary(3));
        }

        /// <summary>
        /// При нулевом окладе оба сервиса возвращают ноль.
        /// </summary>
        [Fact]
        public void ZeroSalaryIsAllowed()
        {
            Employee employee = new Engineer("Лев", 0, new Sberbank());
            Assert.Equal(0, employee.CalculateSalary());
            employee.BankService = new Gazprombank();
            Assert.Equal(0, employee.CalculateSalary());
        }

        /// <summary>
        /// Банк не принимает отрицательные значения даже при прямом вызове.
        /// </summary>
        [Fact]
        public void BanksRejectNegativeSalary()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Sberbank().CalculateSalary(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Gazprombank().CalculateSalary(-1));
        }

        /// <summary>
        /// Отрицательная сумма и доли копеек недопустимы.
        /// </summary>
        [Fact]
        public void InvalidSalaryIsRejected()
        {
            IBankService bank = new Sberbank();
            Assert.Throws<ArgumentOutOfRangeException>(() => new Engineer("Лев", -0.01, bank));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Manager("Ева", 100.001, bank));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Scientist("Яна", double.MaxValue, bank));
            Assert.False(Employee.IsValidSalary(double.NaN));
            Assert.False(Employee.IsValidSalary(double.PositiveInfinity));
            Assert.True(Employee.IsValidSalary(Employee.MaxSalary));
        }

        /// <summary>
        /// Сотруднику можно назначить произвольную реализацию банковского сервиса.
        /// </summary>
        [Fact]
        public void AnotherBankCanBeUsedWithoutChangingEmployee()
        {
            Employee employee = new Scientist("Марк", 10000.25, new Sberbank());
            employee.BankService = new FixedFeeBank();

            Assert.Equal(9990.25, employee.CalculateSalary());
            Assert.Throws<ArgumentNullException>(() => employee.BankService = null!);
            Assert.Equal(9990.25, employee.CalculateSalary());
        }

        /// <summary>
        /// Тестовый банк с фиксированной комиссией.
        /// </summary>
        private class FixedFeeBank : IBankService
        {
            /// <summary>
            /// Название тестового банка.
            /// </summary>
            public string Name => "Тестовый банк";

            /// <summary>
            /// Удерживает десять рублей за перевод.
            /// </summary>
            /// <param name="baseSalary">Оклад сотрудника.</param>
            /// <returns>Сумма за вычетом десяти рублей.</returns>
            public double CalculateSalary(double baseSalary)
            {
                return baseSalary - 10;
            }
        }
    }
}
