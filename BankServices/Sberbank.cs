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
        public double CalculateSalary(double baseSalary)
        {
            if (!double.IsFinite(baseSalary) || baseSalary < 0 || baseSalary >= (double)decimal.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(baseSalary));

            decimal salary = (decimal)baseSalary;
            decimal payment = salary * (1 - 0.01m);
            return (double)Math.Round(payment, 2, MidpointRounding.AwayFromZero);
        }
    }
}
