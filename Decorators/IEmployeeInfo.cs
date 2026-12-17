namespace Decorators
{
    /// <summary>
    /// Описание сотрудника.
    /// </summary>
    public interface IEmployeeInfo
    {
        /// <summary>
        /// Собирает сведения о сотруднике.
        /// </summary>
        /// <returns>Должность и добавленные характеристики.</returns>
        string GetInfo();
    }
}
