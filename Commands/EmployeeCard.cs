using BankServices;
using Decorators;
using Employees;

namespace Commands
{
    /// <summary>
    /// Карточка сотрудника и история ее изменений.
    /// </summary>
    public class EmployeeCard
    {
        readonly Stack<IEmployeeCommand> history = new();

        /// <summary>Сотрудник со всеми добавленными характеристиками.</summary>
        public Employee Employee { get; internal set; }

        /// <summary>Создает карточку сотрудника.</summary>
        /// <param name="employee">Сотрудник</param>
        public EmployeeCard(Employee employee)
        {
            Employee = employee ?? throw new ArgumentNullException(nameof(employee));
        }

        /// <summary>Добавляет характеристику сотруднику.</summary>
        /// <param name="decorator">Сотрудник с новой характеристикой</param>
        /// <returns>true, если характеристика добавлена.</returns>
        public bool AddCharacteristic(EmployeeDecorator decorator)
        {
            ArgumentNullException.ThrowIfNull(decorator);
            return Execute(new AddCharacteristicCommand(this, decorator));
        }

        /// <summary>Меняет банк для выплаты зарплаты.</summary>
        /// <param name="bank">Выбранный банк</param>
        /// <returns>true, если банк изменился.</returns>
        public bool ChangeBank(IBankService bank)
        {
            ArgumentNullException.ThrowIfNull(bank);
            return Execute(new ChangeBankCommand(Employee, bank));
        }

        /// <summary>Запоминает только выполненные команды.</summary>
        /// <param name="command">Команда</param>
        /// <returns>true, если команда выполнена.</returns>
        bool Execute(IEmployeeCommand command)
        {
            if (!command.CanExecute())
                return false;

            command.Execute();
            history.Push(command);
            return true;
        }

        /// <summary>Показывает, какое изменение можно отменить.</summary>
        /// <returns>Название команды или пустая строка, если изменений нет.</returns>
        public string LastChange()
        {
            if (history.Count == 0)
                return "";
            return history.Peek().ToString() ?? "";
        }

        /// <summary>Отменяет последнее изменение карточки.</summary>
        /// <returns>true, если было что отменить.</returns>
        public bool Undo()
        {
            if (history.Count == 0)
                return false;

            history.Pop().Undo();
            return true;
        }
    }
}
