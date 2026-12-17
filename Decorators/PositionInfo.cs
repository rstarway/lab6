namespace Decorators
{
    /// <summary>
    /// Исходное описание сотрудника по должности.
    /// </summary>
    public sealed class PositionInfo : IEmployeeInfo
    {
        private readonly string position;

        /// <summary>
        /// Сохраняет название должности.
        /// </summary>
        /// <param name="position">Название должности.</param>
        public PositionInfo(string position)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(position);
            this.position = position.Trim();
        }

        /// <summary>
        /// Возвращает исходное описание.
        /// </summary>
        /// <returns>Только название должности.</returns>
        public string GetInfo()
        {
            return position;
        }
    }
}
