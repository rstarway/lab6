using BankServices;
using ConsoleApp;
using Decorators;
using Employees;
using Xunit;

namespace Lab6.Tests
{
    /// <summary>
    /// Сценарии работы с консольным меню.
    /// </summary>
    public class MenuTests
    {
        /// <summary>Дополнительная должность для проверки выбора по номеру.</summary>
        private class Intern : Employee
        {
            /// <summary>Создаёт стажёра с данными, введёнными в меню.</summary>
            /// <param name="name">Имя сотрудника.</param>
            /// <param name="salary">Месячный оклад.</param>
            /// <param name="bank">Банк сотрудника.</param>
            public Intern(string name, decimal salary, IBankService bank)
                : base(name, salary, bank, "Стажёр")
            {
            }
        }

        /// <summary>Тестовый банк без комиссии за перевод.</summary>
        private class NoFeeBank : IBankService
        {
            /// <summary>Название в списке банков.</summary>
            public string Name => "Банк без комиссии";

            /// <summary>Перечисляет оклад полностью.</summary>
            /// <param name="baseSalary">Оклад сотрудника.</param>
            /// <returns>Сумма без удержаний.</returns>
            public decimal CalculateSalary(decimal baseSalary) => baseSalary;
        }

        /// <summary>
        /// Передаёт меню последовательность ответов пользователя.
        /// </summary>
        /// <param name="lines">Отдельные строки ввода.</param>
        /// <returns>Весь вывод программы.</returns>
        private static string RunMenu(params string[] lines)
        {
            using StringReader reader = new StringReader(string.Join("\n", lines) + "\n");
            using StringWriter writer = new StringWriter();
            Menu menu = new Menu(reader, writer);
            menu.Run();
            return writer.ToString();
        }

        /// <summary>
        /// Новые пункты получают следующие номера и работают в обычном сценарии меню.
        /// </summary>
        [Fact]
        public void RegisteredOptionsWorkAlongsideStandardOnes()
        {
            string[] commands =
            {
                "1", "4", "Анна", "1000", "3",
                "2", "1", "4",
                "3", "1", "3", "3",
                "0", "3", "0"
            };
            using var reader = new StringReader(string.Join("\n", commands));
            using var writer = new StringWriter();
            var menu = new Menu(reader, writer);
            menu.RegisterPosition("Стажёр", (name, salary, bank) => new Intern(name, salary, bank));
            menu.RegisterBank(new NoFeeBank());
            menu.RegisterAction("Добавить сертификат PET", employee =>
                employee.AddCharacteristic(new IntermediateEnglishCertificate(employee.Info, "PET")));

            menu.Run();

            string result = writer.ToString();
            Assert.Contains("4 - Стажёр", result);
            Assert.Contains("3 - Банк без комиссии", result);
            Assert.Contains("4 - Добавить сертификат PET", result);
            Assert.Contains("Сбербанк | К выплате: 990,00", result);
            Assert.Contains("1. Анна — Стажёр; английский — Intermediate, сертификат: PET" +
                Environment.NewLine + "   Оклад: 1000,00 руб. | Банк без комиссии | К выплате: 1000,00 руб.", result);
        }

        /// <summary>
        /// При совпадающих именах выбор по номеру изменяет только второго сотрудника.
        /// </summary>
        [Fact]
        public void SelectionAndBankChangeAffectOnlyOneEmployee()
        {
            string result = RunMenu(
                "1", "1", "Анна", "0", "1",
                "1", "3", "Анна", "50000.50", "1",
                "2", "8", "2",
                "2", "PET", "29.02.2024",
                "1", "Физика", "Волны", "2022",
                "3", "2", "0", "3", "0");

            string list = result[result.LastIndexOf("1. Анна", StringComparison.Ordinal)..];
            Assert.Contains("1. Анна — Инженер" + Environment.NewLine, list);
            Assert.Contains("Оклад: 0,00 руб. | Сбербанк | К выплате: 0,00 руб.", list);
            Assert.Contains("2. Анна — Учёный; английский — Intermediate, сертификат: PET, " +
                "дата выдачи: 29.02.2024; учёная степень, область наук: Физика, " +
                "тема: «Волны», год защиты: 2022", list);
            Assert.Contains("Оклад: 50000,50 руб. | Газпромбанк | К выплате: 49250,49 руб.", list);
        }

        /// <summary>
        /// Неверные значения не сбрасывают ранее заполненные поля.
        /// </summary>
        [Fact]
        public void InvalidInputRepeatsOnlyCurrentField()
        {
            string result = RunMenu(
                "", "три", "1", "-1", "2", "  ", " Борис ",
                "", "-100", "1e5", "1.001", "5,2.1", "45000,5", "9", "1",
                "2", "1",
                "1", "Химия", "Соли", "0000", "9999", "20", "2020",
                "2", "PET", "29.02.2023", "01.01.9999", "12.03.2021",
                "0", "3", "0");

            Assert.Contains("Поле не может быть пустым", result);
            Assert.Contains("Оклад: 45000,50 руб.", result);
            Assert.Contains("1. Борис — Менеджер; учёная степень, область наук: Химия, тема: «Соли», " +
                "год защиты: 2020; английский — Intermediate, сертификат: PET, дата выдачи: 12.03.2021", result);
        }

        /// <summary>
        /// Enter пропускает отдельные поля, сохраняя сами характеристики.
        /// </summary>
        [Fact]
        public void OptionalFieldsCanBeSkippedIndependently()
        {
            string result = RunMenu(
                "1", "1", "Олег", "123", "2", "2", "1",
                "1", "", "", "",
                "2", "  ", "",
                "1", "", "Оптика", "",
                "2", "", "25.08.2020",
                "0", "3", "0");

            Assert.Contains("1. Олег — Инженер; учёная степень; английский — Intermediate" +
                "; учёная степень, тема: «Оптика»; английский — Intermediate, дата выдачи: 25.08.2020", result);
        }

        /// <summary>
        /// Отмена прерывает только текущую операцию и оставляет прежние данные.
        /// </summary>
        [Fact]
        public void CancelDoesNotSavePartialData()
        {
            string result = RunMenu(
                "2", "3", "1", "0",
                "1", "2", "Иван", "/отмена",
                "1", "2", "Антон", "100", "0",
                "1", "1", "Вера", "100", "1",
                "2", "0", "2", "1",
                "1", "Физика", "Волны", "/отмена",
                "2", "PET", "/отмена",
                "3", "0", "0", "3", "0");

            Assert.Contains("Список пуст", result);
            Assert.DoesNotContain("Иван", result);
            Assert.DoesNotContain("Антон", result);
            Assert.DoesNotContain("Вера — Инженер;", result);
            Assert.DoesNotContain("К выплате: 98,50", result);
            Assert.Contains("1. Вера — Инженер", result);
            Assert.Contains("Сбербанк | К выплате: 99,00", result);
        }

        /// <summary>
        /// Конец потока на разных шагах создания не добавляет неполную запись.
        /// </summary>
        /// <param name="commands">Команды до обрыва ввода.</param>
        [Theory]
        [InlineData("")]
        [InlineData("1")]
        [InlineData("1\n2")]
        [InlineData("1\n2\nНина")]
        [InlineData("1\n2\nНина\n0")]
        [InlineData("1\n2\nНина\nне число")]
        public void EndOfInputStopsCreation(string commands)
        {
            string result = RunMenu(commands);
            Assert.DoesNotContain("Добавлен сотрудник", result);
        }
    }
}
