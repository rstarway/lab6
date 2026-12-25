namespace Commands
{
    /// <summary>
    /// Команда для изменения карточки сотрудника.
    /// </summary>
    interface IEmployeeCommand
    {
        /// <summary>Проверяет, можно ли выполнить команду.</summary>
        /// <returns>true, если можно изменить карточку.</returns>
        bool CanExecute();

        /// <summary>Выполняет команду.</summary>
        void Execute();

        /// <summary>Отменяет выполненную команду.</summary>
        void Undo();
    }
}
