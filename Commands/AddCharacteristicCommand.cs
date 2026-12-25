using Decorators;

namespace Commands
{
    /// <summary>
    /// Добавление характеристики сотруднику.
    /// </summary>
    class AddCharacteristicCommand : IEmployeeCommand
    {
        readonly EmployeeCard card;
        readonly EmployeeDecorator decorator;

        /// <summary>Задает карточку и добавляемую характеристику.</summary>
        /// <param name="card">Карточка сотрудника</param>
        /// <param name="decorator">Сотрудник с новой характеристикой</param>
        public AddCharacteristicCommand(EmployeeCard card, EmployeeDecorator decorator)
        {
            this.card = card;
            this.decorator = decorator;
        }

        /// <summary>Выводит название изменения в карточке.</summary>
        /// <returns>Название команды.</returns>
        public override string ToString()
        {
            return "добавление характеристики";
        }

        /// <inheritdoc/>
        public bool CanExecute()
        {
            return decorator.Employee == card.Employee;
        }

        /// <inheritdoc/>
        public void Execute()
        {
            card.Employee = decorator;
        }

        /// <inheritdoc/>
        public void Undo()
        {
            card.Employee = decorator.Employee;
        }
    }
}
