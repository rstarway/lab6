using BankServices;
using Employees;

namespace Decorators
{
    /// <summary>
    /// Базовый класс для дополнительных характеристик сотрудника.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>Сотрудник до добавления характеристики.</summary>
        public Employee Employee { get; }

        /// <inheritdoc/>
        public override IBankService BankService
        {
            get => Employee.BankService;
            set => Employee.BankService = value;
        }

        /// <summary>
        /// Сохраняет сотрудника, которому добавляем характеристику.
        /// </summary>
        /// <param name="employee">Сотрудник</param>
        protected EmployeeDecorator(Employee employee)
            : base(employee?.Name ?? throw new ArgumentNullException(nameof(employee)),
                employee.BaseSalary, employee.BankService)
        {
            Employee = employee;
        }
    }
}
