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
        /// <summary>Дополнительная должность для проверки фабрики и меню.</summary>
        private class Intern : Employee
        {
            /// <summary>Создаёт стажёра с выбранным банком.</summary>
            /// <param name="name">ФИО сотрудника.</param>
            /// <param name="salary">Месячный оклад.</param>
            /// <param name="bank">Банк для перевода.</param>
            public Intern(string name, double salary, IBankService bank) : base(name, salary, bank)
            {
            }

            /// <inheritdoc/>
            public override string GetInfo() => "Стажёр";
        }

        /// <summary>Новое действие доступно стажёру и отменяется после просмотра отчёта.</summary>
        [Fact]
        public void RegisteredActionCanBeUndoneAfterComparison()
        {
            string[] commands =
            {
                "1", "4", "Анна", "1000", "3",
                "2", "1", "6", "5", "4", "0", "3", "0"
            };
            using var reader = new StringReader(string.Join("\n", commands));
            using var writer = new StringWriter();
            var menu = new Menu(reader, writer);
            menu.RegisterPosition("Стажёр", (name, salary, bank) => new Intern(name, salary, bank));
            menu.RegisterBank(new NoFeeBank());
            menu.RegisterAction("Добавить PET", card =>
                card.AddCharacteristic(new IntermediateEnglishCertificate(card.Employee, "PET")));

            menu.Run();

            string result = writer.ToString();
            Assert.Contains("4 - Стажёр", result);
            Assert.Contains("6 - Добавить PET", result);
            Assert.Contains("Анна — Стажёр; английский — Intermediate, сертификат: PET", result);
            Assert.Contains("Банк с наибольшей выплатой: Банк без комиссии", result);
            Assert.Contains("Изменение отменено.", result);
            Assert.Contains("1. Анна — Стажёр" + Environment.NewLine +
                "   Оклад: 1000,00 руб. | Банк без комиссии | К выплате: 1000,00 руб.", result);
        }

        /// <summary>Тестовый банк без комиссии за перевод.</summary>
        private class NoFeeBank : IBankService
        {
            /// <summary>Название в списке банков.</summary>
            public string Name => "Банк без комиссии";

            /// <summary>Перечисляет оклад полностью.</summary>
            /// <param name="baseSalary">Оклад сотрудника.</param>
            /// <returns>Сумма без удержаний.</returns>
            public double CalculateSalary(double baseSalary) => baseSalary;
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
        /// Новый банк можно выбрать при добавлении сотрудника и при смене банка.
        /// </summary>
        [Fact]
        public void RegisteredBankCanBeSelected()
        {
            string[] commands =
            {
                "1", "1", "Анна", "1000", "3",
                "2", "1", "3", "1", "3", "3",
                "0", "3", "0"
            };
            using var reader = new StringReader(string.Join("\n", commands));
            using var writer = new StringWriter();
            var menu = new Menu(reader, writer);
            menu.RegisterBank(new NoFeeBank());
            menu.Run();

            string result = writer.ToString();
            Assert.Contains("3 - Банк без комиссии", result);
            Assert.Contains("Сбербанк | К выплате: 990,00", result);
            Assert.Contains("1. Анна — Инженер" + Environment.NewLine +
                "   Оклад: 1000,00 руб. | Банк без комиссии | К выплате: 1000,00 руб.", result);
        }

        /// <summary>При выборе банка можно отменить добавление и смену банка.</summary>
        [Fact]
        public void CancelAtBankChoice()
        {
            string result = RunMenu(
                "1", "3", "Иван", "100", "/отмена",
                "1", "2", "Анна", "200", "1",
                "2", "1", "3", "/отмена", "4", "0", "3", "0");

            Assert.DoesNotContain("Иван", result);
            Assert.Contains("Нет изменений для отмены", result);
            Assert.Contains("1. Анна — Менеджер", result);
            Assert.Contains("Сбербанк | К выплате: 198,00", result);
        }

        /// <summary>Оклад с ошибкой нужно ввести еще раз.</summary>
        /// <param name="salary">Ошибочный оклад</param>
        [Theory]
        [InlineData("79228162514264337593543950335")]
        [InlineData("NaN")]
        [InlineData("Infinity")]
        [InlineData("1000,000")]
        [InlineData("1000.")]
        [InlineData(".25")]
        [InlineData("5,2.1")]
        public void WrongSalaryIsNotSaved(string salary)
        {
            string result = RunMenu("1", "1", "Олег", salary, "1000.20", "2", "0");
            Assert.Contains("Оклад: 1000,20 руб. | Газпромбанк | К выплате: 985,20 руб.", result);
        }

        /// <summary>История сохраняется при переходе между карточками.</summary>
        [Fact]
        public void UndoAfterOpeningCardAgain()
        {
            string result = RunMenu(
                "1", "1", "Иван", "60000", "1",
                "1", "2", "Иван", "50000", "2",
                "2", "1", "1", "Физика", "", "", "3", "2", "0",
                "2", "2", "2", "PET", "", "0",
                "2", "1", "4", "0", "3", "0");

            string list = result[result.LastIndexOf("1. Иван", StringComparison.Ordinal)..];
            Assert.Contains("1. Иван — Инженер; учёная степень, область наук: Физика", list);
            Assert.Contains("Сбербанк | К выплате: 59400,00", list);
            Assert.Contains("2. Иван — Менеджер; английский — Intermediate, сертификат: PET", list);
            Assert.Contains("Газпромбанк | К выплате: 49250,00", list);
        }

        /// <summary>Прерванный ввод не попадает в историю.</summary>
        [Fact]
        public void CancelledDegreeDoesNotAffectUndo()
        {
            string result = RunMenu("1", "1", "Олег", "100", "1", "2", "1",
                "2", "PET", "", "1", "Физика", "/отмена", "4", "0", "3", "0");

            Assert.Contains("Изменение отменено", result);
            Assert.Contains("1. Олег — Инженер" + Environment.NewLine, result);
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

        /// <summary>После просмотра обоих сравнений можно отменить смену банка.</summary>
        [Fact]
        public void ReportsAndUndoInMenu()
        {
            string result = RunMenu(
                "1", "1", "Семён", "60000", "1",
                "2", "1", "1", "Физика", "", "2022", "3", "2", "5", "0",
                "5", "2", "1", "4", "0", "4", "0");

            Assert.Contains("=== Сравнение банков для сотрудника ===", result);
            Assert.Contains("=== Сравнение банков для предприятия ===", result);
            Assert.Contains("Сбербанк (изменение выплаты: +300,00 руб.)", result);
            Assert.Contains("Текущий банк: Газпромбанк", result);
            Assert.Contains("1. Семён | Сбербанк", result);
            Assert.Contains("Комиссия: 600,00 руб. | К выплате: 59400,00 руб.", result);
        }

        /// <summary>В сравнении участвует и добавленный в меню банк.</summary>
        [Fact]
        public void ComparisonIncludesNewBank()
        {
            string[] commands = { "1", "1", "Вера", "1000", "1", "5", "0" };
            using var reader = new StringReader(string.Join("\n", commands));
            using var writer = new StringWriter();
            var menu = new Menu(reader, writer);
            menu.RegisterBank(new NoFeeBank());
            menu.Run();

            string result = writer.ToString();
            Assert.Contains("Банк без комиссии (изменение выплаты: +10,00 руб.)", result);
            Assert.Contains("Банк с наибольшей выплатой: Банк без комиссии", result);
            Assert.Contains("Разница между максимумом и минимумом: 15,00 руб.", result);
        }

        /// <summary>Пустые отчеты не выводятся.</summary>
        /// <param name="choice">Пункт главного меню</param>
        [Theory]
        [InlineData("4")]
        [InlineData("5")]
        public void ReportsWithoutEmployees(string choice)
        {
            string result = RunMenu(choice, "0");
            Assert.Contains("Список пуст", result);
            Assert.DoesNotContain("Итого по предприятию", result);
            Assert.DoesNotContain("Банк с наибольшей выплатой", result);
        }
    }
}
