using System.Globalization;

namespace Decorators
{
    /// <summary>
    /// Английский уровня Intermediate с необязательным сертификатом.
    /// </summary>
    public sealed class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        /// Название сертификата.
        /// </summary>
        public string? CertificateName { get; }

        /// <summary>
        /// Дата выдачи сертификата.
        /// </summary>
        public DateOnly? CertificateDate { get; }

        /// <summary>Год выдачи, если известна дата сертификата.</summary>
        public int? YearOfCertificate => CertificateDate?.Year;

        /// <summary>
        /// Добавляет уровень английского и сведения о сертификате.
        /// </summary>
        /// <param name="inner">Прежнее описание.</param>
        /// <param name="certificateName">Название сертификата.</param>
        /// <param name="certificateDate">Дата выдачи.</param>
        public IntermediateEnglishCertificate(IEmployeeInfo inner, string? certificateName = null,
            DateOnly? certificateDate = null) : base(inner)
        {
            if (certificateDate > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentOutOfRangeException(nameof(certificateDate));

            CertificateName = certificateName?.Trim();
            CertificateDate = certificateDate;
        }

        /// <summary>
        /// Дописывает уровень языка и известные данные сертификата.
        /// </summary>
        /// <returns>Описание сотрудника с уровнем английского.</returns>
        public override string GetInfo()
        {
            string result = Inner.GetInfo() + "; английский — Intermediate";
            if (!string.IsNullOrEmpty(CertificateName))
                result += ", сертификат: " + CertificateName;
            if (CertificateDate.HasValue)
                result += ", дата выдачи: " + CertificateDate.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            return result;
        }
    }
}
