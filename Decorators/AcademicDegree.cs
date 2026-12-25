using Employees;

namespace Decorators
{
    /// <summary>
    /// Учёная степень и сведения о защите диссертации.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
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
        /// Добавляет сотруднику ученую степень.
        /// </summary>
        /// <param name="employee">Сотрудник</param>
        /// <param name="scienceArea">Область наук.</param>
        /// <param name="dissertationTitle">Тема диссертации.</param>
        /// <param name="year">Год защиты.</param>
        public AcademicDegree(Employee employee, string? scienceArea = null,
            string? dissertationTitle = null, int? year = null) : base(employee)
        {
            if (year < 1 || year > DateTime.Today.Year)
                throw new ArgumentOutOfRangeException(nameof(year));

            ScienceArea = scienceArea?.Trim();
            DissertationTitle = dissertationTitle?.Trim();
            Year = year;
        }

        /// <summary>
        /// Добавляет к должности сведения о защите диссертации.
        /// </summary>
        /// <returns>Описание сотрудника с учёной степенью.</returns>
        public override string GetInfo()
        {
            string result = Employee.GetInfo() + "; учёная степень";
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
