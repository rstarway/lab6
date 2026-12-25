using Employees;
using System.Globalization;

namespace Decorators
{
    /// <summary>
    /// Английский уровня Intermediate с необязательным сертификатом.
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Название сертификата.
        /// </summary>
        public string? ExaminationTitle { get; }

        /// <summary>
        /// Дата выдачи сертификата.
        /// </summary>
        public DateOnly? CertificateDate { get; }

        /// <summary>Год выдачи, если известна дата сертификата.</summary>
        public int? YearOfCertificate => CertificateDate?.Year;

        /// <summary>
        /// Добавляет уровень английского и сведения о сертификате.
        /// </summary>
        /// <param name="employee">Сотрудник</param>
        /// <param name="examinationTitle">Название сертификата.</param>
        /// <param name="certificateDate">Дата выдачи.</param>
        public IntermediateEnglishCertificate(Employee employee, string? examinationTitle = null,
            DateOnly? certificateDate = null) : base(employee)
        {
            if (certificateDate > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentOutOfRangeException(nameof(certificateDate));

            ExaminationTitle = examinationTitle?.Trim();
            CertificateDate = certificateDate;
        }

        /// <summary>
        /// Добавляет сведения об английском языке и сертификате.
        /// </summary>
        /// <returns>Описание сотрудника с уровнем английского.</returns>
        public override string GetInfo()
        {
            string result = Employee.GetInfo() + "; английский — Intermediate";
            if (!string.IsNullOrEmpty(ExaminationTitle))
                result += ", сертификат: " + ExaminationTitle;
            if (CertificateDate.HasValue)
                result += ", дата выдачи: " + CertificateDate.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            return result;
        }
    }
}
