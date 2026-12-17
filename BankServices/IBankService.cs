namespace BankServices
{
    /// <summary>
    /// Сервис перечисления зарплаты сотруднику.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Название банка.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Учитывает комиссию за перевод.
        /// </summary>
        /// <param name="baseSalary">Месячный оклад.</param>
        /// <returns>Сумма к выплате в рублях с копейками.</returns>
        decimal CalculateSalary(decimal baseSalary);
    }
}
