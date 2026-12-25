using BankServices;
using Commands;
using Decorators;
using Employees;
using Xunit;

namespace Lab6.Tests
{
    /// <summary>
    /// Проверки должностей и накопления характеристик.
    /// </summary>
    public class EmployeeTests
    {
        /// <summary>Каждый номер в списке фабрики соответствует должности созданного сотрудника.</summary>
        [Fact]
        public void FactoryCreatesListedPositions()
        {
            var factory = new EmployeeFactory();
            var bank = new Sberbank();
            for (int i = 1; i <= factory.PositionCount; i++)
            {
                Employee employee = factory.Create(i, "Анна", 1000, bank);
                Assert.Equal(factory.GetPositionName(i), employee.GetInfo());
                Assert.Same(bank, employee.BankService);
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => factory.Create(0, "Анна", 1000, bank));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                factory.Create(factory.PositionCount + 1, "Анна", 1000, bank));
        }

        /// <summary>
        /// До добавления характеристик выводится только должность.
        /// </summary>
        [Fact]
        public void NewEmployeeReturnsOnlyPosition()
        {
            IBankService bank = new Sberbank();

            Assert.Equal("Инженер", new Engineer("Вера", 45000, bank).GetInfo());
            Assert.Equal("Менеджер", new Manager("Юрий", 38000, bank).GetInfo());
            Assert.Equal("Учёный", new Scientist("Иван", 61000, bank).GetInfo());
        }

        /// <summary>
        /// Степень и английский дополняют должность, оклад остается прежним.
        /// </summary>
        [Fact]
        public void AddingDegreeThenEnglishPreservesOriginalEngineer()
        {
            Engineer engineer = new Engineer("Анна", 50000, new Sberbank());
            var degree = new AcademicDegree(engineer, "Физика", "Волны", 2021);
            var english = new IntermediateEnglishCertificate(degree, "PET",
                new DateOnly(2024, 2, 29));
            Employee employee = english;
            Assert.Equal("PET", english.ExaminationTitle);
            Assert.Equal(2024, english.YearOfCertificate);

            Assert.Same(engineer, degree.Employee);
            Assert.Same(degree, english.Employee);
            Assert.Equal("Инженер; учёная степень, область наук: Физика, тема: «Волны», год защиты: 2021" +
                "; английский — Intermediate, сертификат: PET, дата выдачи: 29.02.2024", employee.GetInfo());
            Assert.Equal("Анна", employee.Name);
            Assert.Equal(50000, employee.BaseSalary);
            Assert.Equal(49500, employee.CalculateSalary());
        }

        /// <summary>
        /// Обратный порядок и повторное добавление сохраняют обе пары данных.
        /// </summary>
        [Fact]
        public void RepeatedCharacteristicsStayInOrder()
        {
            Employee employee = new Scientist("Олег", 70000, new Gazprombank());
            employee = new IntermediateEnglishCertificate(employee, "PET");
            employee = new AcademicDegree(employee, "Биология");
            employee = new IntermediateEnglishCertificate(employee, "IELTS");
            employee = new AcademicDegree(employee, "Химия");

            Assert.Equal("Учёный; английский — Intermediate, сертификат: PET" +
                "; учёная степень, область наук: Биология" +
                "; английский — Intermediate, сертификат: IELTS" +
                "; учёная степень, область наук: Химия", employee.GetInfo());
        }

        /// <summary>
        /// Для каждой характеристики можно пропустить все или часть полей.
        /// </summary>
        [Fact]
        public void MissingFieldsLeaveNoEmptyLabels()
        {
            Employee info = new Manager("Иван", 20000, new Sberbank());
            Assert.Equal("Менеджер; учёная степень", new AcademicDegree(info, "  ", "").GetInfo());
            Assert.Equal("Менеджер; английский — Intermediate",
                new IntermediateEnglishCertificate(info).GetInfo());
            Assert.Equal("Менеджер; учёная степень, год защиты: 2020",
                new AcademicDegree(info, year: 2020).GetInfo());
            Assert.Equal("Менеджер; учёная степень, тема: «Оптика»",
                new AcademicDegree(info, dissertationTitle: " Оптика ").GetInfo());
            Assert.Equal("Менеджер; английский — Intermediate, дата выдачи: 05.04.2022",
                new IntermediateEnglishCertificate(info, certificateDate: new DateOnly(2022, 4, 5)).GetInfo());
        }

        /// <summary>
        /// Совпадение имени и должности не даёт подменить чужое описание.
        /// </summary>
        [Fact]
        public void CannotAddAnotherEmployeesDecorator()
        {
            var first = new EmployeeCard(new Manager("Виктор", 40000, new Sberbank()));
            var second = new EmployeeCard(new Manager("Виктор", 40000, new Sberbank()));
            AcademicDegree degree = new AcademicDegree(first.Employee, "Экономика");

            Assert.False(second.AddCharacteristic(degree));
            Assert.False(second.Undo());
            Assert.Equal("Менеджер", second.Employee.GetInfo());
            first.AddCharacteristic(degree);
            Assert.Contains("Экономика", first.Employee.GetInfo());
        }

        /// <summary>
        /// Заранее созданный декоратор не может затереть свежие изменения.
        /// </summary>
        [Fact]
        public void CannotReplaceCurrentDescriptionWithOldBranch()
        {
            Employee employee = new Engineer("Илья", 52000, new Gazprombank());
            var card = new EmployeeCard(employee);
            var degree = new AcademicDegree(employee);
            var english = new IntermediateEnglishCertificate(employee, "PET");
            Assert.True(card.AddCharacteristic(english));
            Assert.False(card.AddCharacteristic(degree));
            Assert.Same(english, card.Employee);
            Assert.True(card.Undo());
            Assert.Same(employee, card.Employee);
        }

        /// <summary>
        /// Банк меняется и через декоратор, и через самого сотрудника.
        /// </summary>
        [Fact]
        public void DecoratorsUseTheSameBankAsEmployee()
        {
            var engineer = new Engineer("Иван", 60000, new Sberbank());
            var degree = new AcademicDegree(engineer);
            Employee employee = new IntermediateEnglishCertificate(degree);
            employee.BankService = new Gazprombank();

            Assert.Same(engineer.BankService, employee.BankService);
            Assert.Equal(59100, engineer.CalculateSalary());
            engineer.BankService = new Sberbank();
            Assert.Equal(59400, employee.CalculateSalary());
            Assert.Same(degree.BankService, employee.BankService);
        }

        /// <summary>
        /// Пустое имя, неверный год и будущая дата отклоняются и вне меню.
        /// </summary>
        [Fact]
        public void InvalidEmployeeDataIsRejected()
        {
            Assert.Throws<ArgumentException>(() => new Scientist("  ", 0, new Gazprombank()));
            Employee info = new Scientist("Иван", 20000, new Sberbank());
            Assert.Throws<ArgumentOutOfRangeException>(() => new AcademicDegree(info, year: 0));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new AcademicDegree(info, year: DateTime.Today.Year + 1));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new IntermediateEnglishCertificate(info, certificateDate: DateOnly.MaxValue));
        }
    }
}
