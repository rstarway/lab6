namespace BankServices
{
    /// <summary>
    /// Перечисление зарплаты через Газпромбанк.
    /// </summary>
    public class Gazprombank : IBankService
    {
        /// <summary>
        /// Название банка.
        /// </summary>
        public string Name => "Газпромбанк";

        /// <summary>
        /// Удерживает 1,5 % от оклада.
        /// </summary>
        /// <param name="baseSalary">Оклад до удержания комиссии.</param>
        /// <returns>Выплата, округлённая до копеек.</returns>
        public decimal CalculateSalary(decimal baseSalary)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(baseSalary);
            decimal payment = baseSalary - baseSalary * 0.015m;
            return Math.Round(payment, 2, MidpointRounding.AwayFromZero);
        }
    }
}
