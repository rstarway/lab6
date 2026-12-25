using BankServices;
using Commands;
using Decorators;
using Employees;
using Xunit;

namespace Lab6.Tests
{
    /// <summary>Проверки отмены изменений в карточке.</summary>
    public class CommandTests
    {
        /// <summary>Неполная команда не сбрасывает предыдущую запись в истории.</summary>
        [Fact]
        public void MissingCommandArgumentsKeepHistory()
        {
            var employee = new Engineer("Олег", 60000, new Sberbank());
            var card = new EmployeeCard(employee);
            card.AddCharacteristic(new AcademicDegree(employee));

            Assert.Throws<ArgumentNullException>(() => new AcademicDegree(null!));
            Assert.Throws<ArgumentNullException>(() => card.AddCharacteristic(null!));
            Assert.Throws<ArgumentNullException>(() => card.ChangeBank(null!));
            Assert.True(card.Undo());
            Assert.Same(employee, card.Employee);
            Assert.False(card.Undo());
        }

        /// <summary>Команды отменяются в обратном порядке.</summary>
        [Fact]
        public void UndoChangesOneByOne()
        {
            var bank = new Sberbank();
            var engineer = new Engineer("Олег", 60000, bank);
            var card = new EmployeeCard(engineer);
            var degree = new AcademicDegree(engineer, "Физика");

            Assert.True(card.AddCharacteristic(degree));
            Assert.True(card.ChangeBank(new Gazprombank()));
            Assert.True(card.AddCharacteristic(new IntermediateEnglishCertificate(card.Employee, "PET")));

            Assert.True(card.Undo());
            Assert.Same(degree, card.Employee);
            Assert.Equal(59100, card.Employee.CalculateSalary());
            Assert.True(card.Undo());
            Assert.Same(bank, card.Employee.BankService);
            Assert.Equal(59400, card.Employee.CalculateSalary());
            Assert.True(card.Undo());
            Assert.Same(engineer, card.Employee);
            Assert.False(card.Undo());
        }

        /// <summary>Повторный выбор того же банка не добавляет команду.</summary>
        [Fact]
        public void SameBankDoesNotAddCommand()
        {
            var bank = new Gazprombank();
            var card = new EmployeeCard(new Manager("Вера", 45000, new Sberbank()));
            Assert.True(card.ChangeBank(bank));
            Assert.False(card.ChangeBank(bank));
            Assert.Contains("Сбербанк", card.LastChange());
            Assert.True(card.Undo());
            Assert.IsType<Sberbank>(card.Employee.BankService);
            Assert.Empty(card.LastChange());
            Assert.False(card.Undo());
        }

        /// <summary>Отмена снимает только последнюю из двух одинаковых характеристик.</summary>
        [Fact]
        public void UndoSecondCertificate()
        {
            var card = new EmployeeCard(new Scientist("Елена", 54000, new Sberbank()));
            card.AddCharacteristic(new IntermediateEnglishCertificate(card.Employee, "PET"));
            card.AddCharacteristic(new IntermediateEnglishCertificate(card.Employee, "IELTS"));
            card.Undo();
            Assert.Equal("Учёный; английский — Intermediate, сертификат: PET", card.Employee.GetInfo());
        }
    }
}
