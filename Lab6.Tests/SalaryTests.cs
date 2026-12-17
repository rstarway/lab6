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
            Employee employee = new Manager("Павел", 60000m, new Sberbank());
            employee.AddCharacteristic(new AcademicDegree(employee.Info, "Экономика"));
            IEmployeeInfo description = employee.Info;

            Assert.Equal(59400m, employee.CalculateSalary());
            Assert.Equal(59400m, employee.CalculateSalary());
            employee.BankService = new Gazprombank();
            Assert.Equal(59100m, employee.CalculateSalary());
            employee.BankService = new Sberbank();
            Assert.Equal(59400m, employee.CalculateSalary());

            Assert.Equal(60000m, employee.BaseSalary);
            Assert.Same(description, employee.Info);
        }

        /// <summary>
        /// Округляется выплата после вычета комиссии, половина копейки идёт вверх.
        /// </summary>
        [Fact]
        public void OnlyFinalPaymentIsRounded()
        {
            IBankService sber = new Sberbank();
            IBankService gazprom = new Gazprombank();

            Assert.Equal(1.49m, sber.CalculateSalary(1.50m));
            Assert.Equal(0.99m, gazprom.CalculateSalary(1m));
            Assert.Equal(12160.48m, gazprom.CalculateSalary(12345.67m));
            Assert.Equal(12222.21m, sber.CalculateSalary(12345.67m));
        }

        /// <summary>
        /// При нулевом окладе оба сервиса возвращают ноль.
        /// </summary>
        [Fact]
        public void ZeroSalaryIsAllowed()
        {
            Employee employee = new Engineer("Лев", 0m, new Sberbank());
            Assert.Equal(0m, employee.CalculateSalary());
            employee.BankService = new Gazprombank();
            Assert.Equal(0m, employee.CalculateSalary());
        }

        /// <summary>
        /// Банк не принимает отрицательные значения даже при прямом вызове.
        /// </summary>
        [Fact]
        public void BanksRejectNegativeSalary()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Sberbank().CalculateSalary(-1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Gazprombank().CalculateSalary(-1m));
        }

        /// <summary>
        /// Отрицательная сумма и доли копеек недопустимы.
        /// </summary>
        [Fact]
        public void InvalidSalaryIsRejected()
        {
            IBankService bank = new Sberbank();
            Assert.Throws<ArgumentOutOfRangeException>(() => new Engineer("Лев", -0.01m, bank));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Manager("Ева", 100.001m, bank));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Scientist("Яна", decimal.MaxValue, bank));
        }

        /// <summary>
        /// Сотруднику можно назначить произвольную реализацию банковского сервиса.
        /// </summary>
        [Fact]
        public void AnotherBankCanBeUsedWithoutChangingEmployee()
        {
            Employee employee = new Scientist("Марк", 10000.25m, new Sberbank());
            employee.BankService = new FixedFeeBank();

            Assert.Equal(9990.25m, employee.CalculateSalary());
            Assert.Throws<ArgumentNullException>(() => employee.BankService = null!);
            Assert.Equal(9990.25m, employee.CalculateSalary());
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
            public decimal CalculateSalary(decimal baseSalary)
            {
                return baseSalary - 10m;
            }
        }
    }
}
