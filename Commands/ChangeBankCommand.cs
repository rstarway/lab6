using BankServices;
using Employees;

namespace Commands
{
    /// <summary>
    /// Смена банка сотрудника.
    /// </summary>
    class ChangeBankCommand : IEmployeeCommand
    {
        readonly Employee employee;
        readonly IBankService oldBank;
        readonly IBankService newBank;

        /// <summary>Запоминает банк сотрудника до смены.</summary>
        /// <param name="employee">Сотрудник</param>
        /// <param name="bank">Новый банк</param>
        public ChangeBankCommand(Employee employee, IBankService bank)
        {
            this.employee = employee;
            oldBank = employee.BankService;
            newBank = bank;
        }

        /// <summary>Выводит название изменения в карточке.</summary>
        /// <returns>Название команды.</returns>
        public override string ToString()
        {
            return "смена банка с «" + oldBank.Name + "» на «" + newBank.Name + "»";
        }

        /// <inheritdoc/>
        public bool CanExecute()
        {
            return oldBank != newBank;
        }

        /// <inheritdoc/>
        public void Execute()
        {
            employee.BankService = newBank;
        }

        /// <inheritdoc/>
        public void Undo()
        {
            employee.BankService = oldBank;
        }
    }
}
