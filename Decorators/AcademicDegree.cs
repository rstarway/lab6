namespace Decorators
{
    /// <summary>
    /// Учёная степень и сведения о защите диссертации.
    /// </summary>
    public sealed class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Область наук.
        /// </summary>
        public string? ScienceArea { get; }

        /// <summary>
        /// Тема диссертации.
        /// </summary>
        public string? DissertationTitle { get; }

        /// <summary>
        /// Год защиты.
        /// </summary>
        public int? Year { get; }

        /// <summary>
        /// Добавляет учёную степень к описанию сотрудника.
        /// </summary>
        /// <param name="inner">Прежнее описание.</param>
        /// <param name="scienceArea">Область наук.</param>
        /// <param name="dissertationTitle">Тема диссертации.</param>
        /// <param name="year">Год защиты.</param>
        public AcademicDegree(IEmployeeInfo inner, string? scienceArea = null,
            string? dissertationTitle = null, int? year = null) : base(inner)
        {
            if (year < 1 || year > DateTime.Today.Year)
                throw new ArgumentOutOfRangeException(nameof(year));

            ScienceArea = scienceArea?.Trim();
            DissertationTitle = dissertationTitle?.Trim();
            Year = year;
        }

        /// <summary>
        /// Дописывает только указанные сведения о степени.
        /// </summary>
        /// <returns>Описание сотрудника с учёной степенью.</returns>
        public override string GetInfo()
        {
            string result = Inner.GetInfo() + "; учёная степень";
            if (!string.IsNullOrEmpty(ScienceArea))
                result += ", область наук: " + ScienceArea;
            if (!string.IsNullOrEmpty(DissertationTitle))
                result += ", тема: «" + DissertationTitle + "»";
            if (Year.HasValue)
                result += ", год защиты: " + Year;
            return result;
        }
    }
}
