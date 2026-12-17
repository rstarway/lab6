using BankServices;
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
        /// <summary>
        /// До добавления характеристик выводится только должность.
        /// </summary>
        [Fact]
        public void NewEmployeeReturnsOnlyPosition()
        {
            IBankService bank = new Sberbank();

            Assert.Equal("Инженер", new Engineer("Вера", 45000m, bank).GetInfo());
            Assert.Equal("Менеджер", new Manager("Юрий", 38000m, bank).GetInfo());
            Assert.Equal("Учёный", new Scientist("Иван", 61000m, bank).GetInfo());
        }

        /// <summary>
        /// После добавления степени и языка исходный инженер хранит все сведения.
        /// </summary>
        [Fact]
        public void AddingDegreeThenEnglishPreservesOriginalEngineer()
        {
            Engineer engineer = new Engineer("Анна", 50000m, new Sberbank());
            Employee employee = engineer;
            employee.AddCharacteristic(new AcademicDegree(employee.Info, "Физика", "Волны", 2021));
            var english = new IntermediateEnglishCertificate(employee.Info, "PET",
                new DateOnly(2024, 2, 29));
            employee.AddCharacteristic(english);
            Assert.Equal(2024, english.YearOfCertificate);

            Assert.Same(engineer, employee);
            Assert.IsType<Engineer>(employee);
            Assert.Equal("Инженер; учёная степень, область наук: Физика, тема: «Волны», год защиты: 2021" +
                "; английский — Intermediate, сертификат: PET, дата выдачи: 29.02.2024", engineer.GetInfo());
            Assert.Equal("Анна", engineer.Name);
            Assert.Equal(50000m, engineer.BaseSalary);
            Assert.Equal(49500m, engineer.CalculateSalary());
        }

        /// <summary>
        /// Обратный порядок и повторное добавление сохраняют обе пары данных.
        /// </summary>
        [Fact]
        public void RepeatedCharacteristicsStayInOrder()
        {
            Employee employee = new Scientist("Олег", 70000m, new Gazprombank());
            employee.AddCharacteristic(new IntermediateEnglishCertificate(employee.Info, "PET"));
            employee.AddCharacteristic(new AcademicDegree(employee.Info, "Биология"));
            employee.AddCharacteristic(new IntermediateEnglishCertificate(employee.Info, "IELTS"));
            employee.AddCharacteristic(new AcademicDegree(employee.Info, "Химия"));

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
            IEmployeeInfo info = new PositionInfo("Менеджер");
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
            Employee first = new Manager("Виктор", 40000m, new Sberbank());
            Employee second = new Manager("Виктор", 40000m, new Sberbank());
            AcademicDegree degree = new AcademicDegree(first.Info, "Экономика");

            Assert.Throws<ArgumentException>(() => second.AddCharacteristic(degree));
            Assert.Equal("Менеджер", second.GetInfo());
            first.AddCharacteristic(degree);
            Assert.Contains("Экономика", first.GetInfo());
        }

        /// <summary>
        /// Заранее созданный декоратор не может затереть свежие изменения.
        /// </summary>
        [Fact]
        public void CannotReplaceCurrentDescriptionWithOldBranch()
        {
            Employee employee = new Engineer("Илья", 52000m, new Gazprombank());
            AcademicDegree outdated = new AcademicDegree(employee.Info);
            employee.AddCharacteristic(new IntermediateEnglishCertificate(employee.Info, "PET"));
            IEmployeeInfo current = employee.Info;

            Assert.Throws<ArgumentException>(() => employee.AddCharacteristic(outdated));
            Assert.Same(current, employee.Info);
            Assert.Contains("PET", employee.GetInfo());
        }

        /// <summary>
        /// Пустое имя, неверный год и будущая дата отклоняются и вне меню.
        /// </summary>
        [Fact]
        public void InvalidEmployeeDataIsRejected()
        {
            Assert.Throws<ArgumentException>(() => new Scientist("  ", 0m, new Gazprombank()));
            IEmployeeInfo info = new PositionInfo("Учёный");
            Assert.Throws<ArgumentOutOfRangeException>(() => new AcademicDegree(info, year: 0));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new AcademicDegree(info, year: DateTime.Today.Year + 1));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new IntermediateEnglishCertificate(info, certificateDate: DateOnly.MaxValue));
        }
    }
}
