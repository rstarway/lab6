namespace Decorators
{
    /// <summary>
    /// Общая часть декораторов описания сотрудника.
    /// </summary>
    public abstract class EmployeeDecorator : IEmployeeInfo
    {
        /// <summary>
        /// Описание до добавления характеристики.
        /// </summary>
        public IEmployeeInfo Inner { get; }

        /// <summary>
        /// Сохраняет ссылку на предыдущее описание.
        /// </summary>
        /// <param name="inner">Дополняемое описание.</param>
        protected EmployeeDecorator(IEmployeeInfo inner)
        {
            Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        /// <summary>
        /// Дополняет сведения о сотруднике.
        /// </summary>
        /// <returns>Прежнее описание с новой характеристикой.</returns>
        public abstract string GetInfo();
    }
}
