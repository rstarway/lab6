namespace BankServices
{
    /// <summary>
    /// Перечисление зарплаты через Сбербанк.
    /// </summary>
    public class Sberbank : IBankService
    {
        /// <summary>
        /// Название банка.
        /// </summary>
        public string Name => "Сбербанк";

        /// <summary>
        /// Удерживает 1 % от оклада.
        /// </summary>
        /// <param name="baseSalary">Оклад до удержания комиссии.</param>
        /// <returns>Выплата, округлённая до копеек.</returns>
        public decimal CalculateSalary(decimal baseSalary)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(baseSalary);
            decimal payment = baseSalary - baseSalary * 0.01m;
            return Math.Round(payment, 2, MidpointRounding.AwayFromZero);
        }
    }
}
